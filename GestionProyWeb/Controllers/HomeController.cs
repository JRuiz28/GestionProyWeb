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
    public class HomeController : BaseController
    {
        public async Task<ActionResult> Index()
        {
            var totalProject = 0;
            var totalTask = 0;
            var taskComplete = 0;
            var taskPending = 0;

            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            try
            {
                using (var client = new HttpClient())
                {
                    var token = Session["Token"] as string;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var response1 = await client.GetAsync("http://localhost:56782/api/projects/total");
                    var body1 = await response1.Content.ReadAsStringAsync();
                    totalProject = Int32.Parse(body1);

                    var response2 = await client.GetAsync("http://localhost:56782/api/tasks/total");
                    var body2 = await response2.Content.ReadAsStringAsync();
                    totalTask = Int32.Parse(body2);

                    var response3 = await client.GetAsync("http://localhost:56782/api/tasks/totalSuccess");
                    var body3 = await response3.Content.ReadAsStringAsync();
                    taskComplete = Int32.Parse(body3);

                    if (taskComplete <= totalTask)
                        taskPending = totalTask - taskComplete;
                }

            }
            catch
            {

            }

            ViewBag.totalProject = totalProject;
            ViewBag.totalTask = totalTask;
            ViewBag.taskComplete = taskComplete;
            ViewBag.taskPending = taskPending;

            return View();
        }
    }
}