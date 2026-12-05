using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestionProyWeb.Controllers
{
    public class TaskController : BaseController
    {

        [HttpGet]
        public ActionResult Details()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            return View();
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