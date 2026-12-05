using GestionProyWeb.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace GestionProyWeb.Controllers
{
    public class ProjectController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult> Index()
        {
            List<ProjectModel> projects = new List<ProjectModel>();
            try
            {
                if (!SessionValid())
                    return RedirectToAction("Login", "auth");
                
                //Cargar todos los projectos del usuario
                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var response = await client.GetAsync("http://localhost:56782/api/projects/all");
                    var body = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        projects = JsonConvert.DeserializeObject<List<ProjectModel>>(body);
                    }
                    else if ((int)response.StatusCode != 200)
                    {
                        // Token invalid
                        Session.Clear();
                        return RedirectToAction("Login", "auth");
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Debug = "ERROR: " + ex.Message;

            }
            return View(projects);
        }

        [HttpGet]
        public async Task<ActionResult> Details(int ID)
        {
            ProjectModel project = new ProjectModel();
            List<TaskModel> tasks = new List<TaskModel>();

            try
            {
                if (!SessionValid())
                    return RedirectToAction("Login", "auth");

                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    // Cargar la info del proyecto.
                    var response = await client.GetAsync("http://localhost:56782/api/projects/" + ID);
                    var body = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        project = JsonConvert.DeserializeObject<ProjectModel>(body) ?? project;
                        
                        // Para llenar el select de estado.
                        if (project.ID_State.HasValue)
                        {
                            var respState = await client.GetAsync("http://localhost:56782/api/states/" + project.ID_State.Value);
                            if (respState.IsSuccessStatusCode)
                            {
                                var bodyState = await respState.Content.ReadAsStringAsync();
                                ViewBag.StateName = bodyState.Trim('"');
                            }
                        }

                        // Para llenar el select de responsable.
                        if (project.ID_Assigned.HasValue)
                        {
                            var respUser = await client.GetAsync("http://localhost:56782/api/users/" + project.ID_Assigned.Value);
                            if (respUser.IsSuccessStatusCode)
                            {
                                var bodyUser = await respUser.Content.ReadAsStringAsync();
                                var user = JsonConvert.DeserializeObject<UserModel>(bodyUser);
                                ViewBag.AssignedName = user?.Name;
                            }
                        }
                    }

                    // Para cargar el listado de todas las tareas que está en el proyecto.
                    var respTask = await client.GetAsync("http://localhost:56782/api/tasks/pro/" + ID);
                    var bodyTask = await respTask.Content.ReadAsStringAsync();

                    if (respTask.IsSuccessStatusCode)
                    {
                        tasks = JsonConvert.DeserializeObject<List<TaskModel>>(bodyTask) ?? tasks;
                        ViewBag.Tasks = tasks;
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Debug = "ERROR: " + ex.Message;
            }
            return View(project);
        }

        [HttpGet]
        public async Task<ActionResult> Create()
        {
            var states = new List<StateModel>();
            var users = new List<UserModel>();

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
                    var response = await client.GetAsync("http://localhost:56782/api/states/project");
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
                }

                ViewBag.states = new SelectList(states, "ID", "Name");
                ViewBag.users = new SelectList(users, "ID", "Name");

                return View(new ProjectModel());
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            return View(new ProjectModel());
        }

        [HttpPost]
        public async Task<ActionResult> Create(ProjectModel project)
        {
            try
            {
                if (!SessionValid())
                    return RedirectToAction("Login", "auth");

                if (CurrentRole() != 1)
                    return RedirectToAction("Index", "Home");

                var payload = new
                {
                    Name = project.Name,
                    Description = project.Description,
                    DateStart = project.DateStart,
                    DateEnd = project.DateEnd,
                    ID_State = project.ID_State,
                    ID_Assigned = project.ID_Assigned
                };

                var json = JsonConvert.SerializeObject(payload, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("http://localhost:56782/api/projects", content);
                    var body = await response.Content.ReadAsStringAsync();
                }

                TempData["Success"] = "Proyecto creado exitosamente.";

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
            var project = new ProjectModel();
            var states = new List<StateModel>();
            var users = new List<UserModel>();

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


                    // Para llenar los campoos del form de edit.
                    var respProject = await client.GetAsync("http://localhost:56782/api/projects/" + id);
                    var bodyProject = await respProject.Content.ReadAsStringAsync();

                    if (respProject.IsSuccessStatusCode)
                    {
                        project = JsonConvert.DeserializeObject<ProjectModel>(bodyProject) ?? project;
                    }

                    // Para llenar el select de estado.
                    var response = await client.GetAsync("http://localhost:56782/api/states/project");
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
                }

                ViewBag.states = new SelectList(states, "ID", "Name");
                ViewBag.users = new SelectList(users, "ID", "Name");

                return View(project);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            return View(new ProjectModel());
        }

        [HttpPost]
        public async Task<ActionResult> Edit(ProjectModel project)
        {
            try
            {
                if (!SessionValid())
                    return RedirectToAction("Login", "auth");

                if (CurrentRole() != 1)
                    return RedirectToAction("Index", "Home");

                var payload = new
                {
                    Name = project.Name,
                    Description = project.Description,
                    DateStart = project.DateStart,
                    DateEnd = project.DateEnd,
                    ID_State = project.ID_State,
                    ID_Assigned = project.ID_Assigned
                };

                var json = JsonConvert.SerializeObject(payload, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PutAsync("http://localhost:56782/api/projects/" + project.ID, content);
                    var body = await response.Content.ReadAsStringAsync();
                }

                TempData["Success"] = "Proyecto editado exitosamente.";

                return RedirectToAction("Details", "Project", new { id = project.ID });
            }
            catch
            {
                return View();
            }
        }

        [HttpGet]
        public ActionResult EditState()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Delete(int id)
        {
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
                    
                    var response = await client.DeleteAsync("http://localhost:56782/api/projects/" + id);
                    var body = await response.Content.ReadAsStringAsync();
                }

                TempData["Success"] = "Proyecto eliminado exitosamente.";

                return RedirectToAction("Index", "Project");
            }
            catch
            {
                return View();
            }
        }
    }
}