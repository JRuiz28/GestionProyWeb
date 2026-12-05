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
    public class ProjectController : BaseController
    {
        public async Task<ActionResult> Index()
        {
            var projects = new List<ProjectModel>();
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
                    else if ((int)response.StatusCode == 401)
                    {
                        // Token invalid
                        Session.Clear();
                        return RedirectToAction("Login", "auth");
                    }
                }
                
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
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
            try
            {
                var states = new List<StateModel>();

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
                        states = JsonConvert.DeserializeObject<List<StateModel>>(body);
                    }
                }

                ViewBag.states = new SelectList(states, "ID", "Name");
                return View(new ProjectModel());
            }
            catch
            {
                return View();
            }
        }

        /*
        [HttpPost]
        public ActionResult Create()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            if (CurrentRole() != 1)
                return RedirectToAction("Index", "Home");

            return View();
        } */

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