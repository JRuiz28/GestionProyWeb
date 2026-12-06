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
    public class UserController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult> Index()
        {
            List<UserModel> users = new List<UserModel>();
            List<ProjectModel> projects = new List<ProjectModel>();

            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            if (CurrentRole() != 1)
                return RedirectToAction("Index", "Home");

            try
            {

                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var response = await client.GetAsync("http://localhost:56782/api/users/all");
                    var body = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        users = JsonConvert.DeserializeObject<List<UserModel>>(body);
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Debug = "ERROR: " + ex.Message;
            }

            return View(users);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            if (CurrentRole() != 1)
                return RedirectToAction("Index", "Home");

            ViewBag.roles = new SelectList(new[] {
                new { Value = 1, Text = "Administrador" },
                new { Value = 2, Text = "Usuario" }
            }, "Value", "Text");

            ViewBag.states = new SelectList(new[] {
                new { Value = true, Text = "Activo" },
                new { Value = false, Text = "Inactivo" }
            }, "Value", "Text", true);

            return View(new UserModel());
        }

        [HttpPost]
        public async Task<ActionResult> Create(UserModel user)
        {
            try
            {
                if (!SessionValid())
                    return RedirectToAction("Login", "auth");

                if (CurrentRole() != 1)
                    return RedirectToAction("Index", "Home");

                var payload = new
                {
                    Name = user.Name,
                    Email = user.Email,
                    PassHash = user.PassHash,
                    ID_Role = user.ID_Role,
                    State = user.State,
                };

                var json = JsonConvert.SerializeObject(payload, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("http://localhost:56782/api/users", content);
                    var body = await response.Content.ReadAsStringAsync();
                }

                TempData["Success"] = "Uusario creado exitosamente.";

                return RedirectToAction("Index", "User");
            }
            catch
            {
                return View();
            }
        }
        
        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            var user = new UserModel();

            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            if (CurrentRole() != 1)
                return RedirectToAction("Index", "Home");

            try
            {
                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);


                    // Para llenar los campoos del form de edit.
                    var response = await client.GetAsync("http://localhost:56782/api/users/" + id);
                    var body = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        user = JsonConvert.DeserializeObject<UserModel>(body) ?? user;
                    }


                    ViewBag.roles = new SelectList(new[] {
                        new { Value = 1, Text = "Administrador" },
                        new { Value = 2, Text = "Usuario" }
                    }, "Value", "Text");

                    ViewBag.states = new SelectList(new[] {
                        new { Value = true, Text = "Activo" },
                        new { Value = false, Text = "Inactivo" }
                    }, "Value", "Text", true);
                }
            }
            catch
            {

            }

            return View(user);
        }


        [HttpPost]
        public async Task<ActionResult> Edit(UserModel user)
        {
            try
            {
                if (!SessionValid())
                    return RedirectToAction("Login", "auth");

                if (CurrentRole() != 1)
                    return RedirectToAction("Index", "Home");

                var payload = new
                {
                    Name = user.Name,
                    Email = user.Email,
                    PassHash = user.PassHash,
                    ID_Role = user.ID_Role,
                    State = user.State
                };

                var json = JsonConvert.SerializeObject(payload, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PutAsync("http://localhost:56782/api/users/" + user.ID, content);
                    var body = await response.Content.ReadAsStringAsync();
                }

                TempData["Success"] = "Usuario editado exitosamente.";

                return RedirectToAction("Index", "Project");
            }
            catch
            {
                return View();
            }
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

                    var response = await client.DeleteAsync("http://localhost:56782/api/users/" + id);
                    var body = await response.Content.ReadAsStringAsync();
                }

                TempData["Success"] = "Usuario eliminado exitosamente.";

                return RedirectToAction("Index", "User");
            }
            catch
            {
                return View();
            }
        }
    }
}