using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestionProyWeb.Controllers
{
    public class UserController : BaseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            if (CurrentRole() != 1)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (!SessionValid())
                return RedirectToAction("Login", "auth");

            if (CurrentRole() != 1)
                return RedirectToAction("Index", "Home");

            return View();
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
    }
}