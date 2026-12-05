using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestionProyWeb.Controllers
{
    public class HomeController : BaseController
    {
        public ActionResult Index()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            return View();
        }
    }
}