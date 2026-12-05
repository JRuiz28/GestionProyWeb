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
        public ActionResult Details()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            return View();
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
                    var response = await client.GetAsync("http://localhost:56782/api/states/project");
                    var body = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        states = JsonConvert.DeserializeObject<List<StateModel>>(body) ?? states;
                    }

                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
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
        public ActionResult Edit()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            if (CurrentRole() != 1)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpGet]
        public ActionResult EditState()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            return View();
        }
    }
}