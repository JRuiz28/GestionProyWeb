using GestionProyWeb.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GestionProyWeb.Controllers
{
    public class TaskController : BaseController
    {

        [HttpGet]
        public async Task<ActionResult> Details(int id)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    // Obtener tarea
                    var response = await client.GetAsync("http://localhost:56782/api/tasks/" + id);
                    var body = await response.Content.ReadAsStringAsync();

                    var task = JsonConvert.DeserializeObject<TaskModel>(body);

                    // Obtener estado
                    var respState = await client.GetAsync("http://localhost:56782/api/states/" + task.ID_State);
                    string stateName = "Sin estado";

                    if (respState.IsSuccessStatusCode)
                    {
                        stateName = await respState.Content.ReadAsStringAsync();
                    }

                    // Obtener prioridad
                    var respPriority = await client.GetAsync("http://localhost:56782/api/priority/" + task.ID_Priority);

                    string priorityName = "Sin prioridad";

                    if (respPriority.IsSuccessStatusCode)
                    {
                        priorityName = await respPriority.Content.ReadAsStringAsync();
                    }
                    
                    return Json(new
                    {
                        task.ID,
                        task.Title,
                        task.Description,
                        task.ID_Assigned,
                        task.ID_State,
                        task.ID_Project,
                        task.ID_Priority,
                        task.CreatedIn,
                        task.ExpiredIn,
                        StateName = stateName,
                        PriorityName = priorityName
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult> Create(int id)
        {
            var states = new List<StateModel>();
            var users = new List<UserModel>();
            var priorities = new List<PriorityModel>();
            var task = new TaskModel
            {
                ID_Project = id
            };

            try
            {
                if (!SessionValid())
                    return RedirectToAction("Login", "auth");

                if (CurrentRole() != 1)
                    return RedirectToAction("Index", "Home");

                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    // Para llenar el select de estado.
                    var response = await client.GetAsync("http://localhost:56782/api/states/task");
                    var body = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        states = JsonConvert.DeserializeObject<List<StateModel>>(body) ?? states;
                    }

                    // Para llenar el select de responsable.
                    var respUsers = await client.GetAsync("http://localhost:56782/api/users/all");
                    var bodyUsers = await respUsers.Content.ReadAsStringAsync();

                    if (respUsers.IsSuccessStatusCode)
                    {
                        users = JsonConvert.DeserializeObject<List<UserModel>>(bodyUsers) ?? users;
                    }

                    // Para llenar el select de prioridad.
                    var respPrio = await client.GetAsync("http://localhost:56782/api/priority/all");
                    var bodyPrio = await respPrio.Content.ReadAsStringAsync();

                    if (respPrio.IsSuccessStatusCode)
                    {
                        priorities = JsonConvert.DeserializeObject<List<PriorityModel>>(bodyPrio) ?? priorities;
                    }
                }

                ViewBag.states = new SelectList(states, "ID", "Name");
                ViewBag.users = new SelectList(users, "ID", "Name");
                ViewBag.priorities = new SelectList(priorities, "ID", "Name");

                return View(task);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            return View(task);
        }

        [HttpPost]
        public async Task<ActionResult> Create(TaskModel task)
        {
            try
            {
                if (!SessionValid())
                    return RedirectToAction("Login", "auth");

                if (CurrentRole() != 1)
                    return RedirectToAction("Index", "Home");

                var payload = new
                {
                    Title = task.Title,
                    Description = task.Description,
                    ID_Project = task.ID_Project,
                    ID_Assigned = task.ID_Assigned,
                    ID_State = task.ID_State,
                    ID_priority = task.ID_Priority,
                    ExpiredIn = task.ExpiredIn
                };

                var json = JsonConvert.SerializeObject(payload, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("http://localhost:56782/api/tasks", content);
                    var body = await response.Content.ReadAsStringAsync();
                }

                TempData["Success"] = "Tarea creado exitosamente.";

                return RedirectToAction("Index", "Project");
            }
            catch
            {
                return View();
            }
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            var task = new TaskModel();
            var states = new List<StateModel>();
            var priorities = new List<PriorityModel>();
            var users = new List<UserModel>();

            try
            {
                if (!SessionValid())
                    return RedirectToAction("Login", "auth");

                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    // Para llenar los campoos del form de edit.
                    var respTask = await client.GetAsync("http://localhost:56782/api/tasks/" + id);
                    var bodyTask = await respTask.Content.ReadAsStringAsync();

                    if (respTask.IsSuccessStatusCode)
                    {
                        task = JsonConvert.DeserializeObject<TaskModel>(bodyTask) ?? task;
                    }

                    // Para llenar el select de estado.
                    var response = await client.GetAsync("http://localhost:56782/api/states/task");
                    var body = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        states = JsonConvert.DeserializeObject<List<StateModel>>(body) ?? states;
                    }

                    // Para llenar el select de responsable.
                    var respUsers = await client.GetAsync("http://localhost:56782/api/users/all");
                    var bodyUsers = await respUsers.Content.ReadAsStringAsync();

                    if (respUsers.IsSuccessStatusCode)
                    {
                        users = JsonConvert.DeserializeObject<List<UserModel>>(bodyUsers) ?? users;
                    }

                    // Para llenar el select de prioridad.
                    var respPrio = await client.GetAsync("http://localhost:56782/api/priority/all");
                    var bodyPrio = await respPrio.Content.ReadAsStringAsync();

                    if (respPrio.IsSuccessStatusCode)
                    {
                        priorities = JsonConvert.DeserializeObject<List<PriorityModel>>(bodyPrio) ?? priorities;
                    }
                }

                ViewBag.states = new SelectList(states, "ID", "Name");
                ViewBag.users = new SelectList(users, "ID", "Name");
                ViewBag.priorities = new SelectList(priorities, "ID", "Name");

                return View(task);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            return View(new TaskModel());
        }

        [HttpPost]
        public async Task<ActionResult> Edit(TaskModel task)
        {
            try
            {
                if (!SessionValid())
                    return RedirectToAction("Login", "auth");

                var payload = new
                {
                    Title = task.Title,
                    Description = task.Description,
                    ID_Project = task.ID_Project,
                    ID_Assigned = task.ID_Assigned,
                    ID_State = task.ID_State,
                    ID_priority = task.ID_Priority,
                    ExpiredIn = task.ExpiredIn
                };

                var json = JsonConvert.SerializeObject(payload, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PutAsync("http://localhost:56782/api/tasks/" + task.ID, content);
                    var body = await response.Content.ReadAsStringAsync();
                }

                TempData["Success"] = "Proyecto editado exitosamente.";

                return RedirectToAction("Index", "Project");
            }
            catch
            {
                return View();
            }
        }
    }
}