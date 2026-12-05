using GestionProyWeb.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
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
        public ActionResult Create()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            return View();
        }

        [HttpGet]
        public ActionResult Edit()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            return View();
        }

    }
}