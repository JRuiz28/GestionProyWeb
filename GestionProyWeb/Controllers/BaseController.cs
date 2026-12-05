using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestionProyWeb.Controllers
{
    public class BaseController : Controller
    {
        protected bool SessionValid()
        {
            var token = Session["Token"] as string;
            var expira = Session["Expire"] as DateTime?;

            return 
                !string.IsNullOrEmpty(token)
                && expira != null
                && expira > DateTime.Now;
        }

        protected int CurrentRole()
        {
            var rol = Session["Role"] as int?;

            return rol ?? 0;
        }
    }
}