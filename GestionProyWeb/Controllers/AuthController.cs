using GestionProyWeb.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace GestionProyWeb.Controllers
{
    public class AuthController : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Login(LoginModel model)
        {
            try
            {
                int statusCode = 0;
                string body;

                using (var client = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(model);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    
                    var response = await client.PostAsync("http://localhost:56782/api/auth/login", content);

                    body = await response.Content.ReadAsStringAsync();
                    statusCode = (int)response.StatusCode;
                }

                if (statusCode != 200)
                {
                    ViewBag.Error = "Usuario o contraseña no son correctos.";
                    return View(model);
                }

                var auth = JsonConvert.DeserializeObject<AuthModel>(body);

                Session["Token"] = auth.Token;
                Session["UserName"] = auth.User.Name;
                Session["Role"] = auth.User.ID_Role;
                Session["Expire"] = getExpire(auth.Token);

                return RedirectToAction("Index", "Project");
            }
            catch
            {
                return View(model);
            }
        }

        [HttpGet]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login", "Auth");
        }

        protected DateTime? getExpire(string token)
        {
            try
            {
                var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
                return jwt.ValidTo.ToLocalTime();
            }
            catch
            {
                return null;
            }
        }
    }
}
