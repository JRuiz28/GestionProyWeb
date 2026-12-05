using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GestionProyWeb.Models
{
    public class AuthModel
    {
        public string Token { get; set; }
        public UserModel User { get; set; }
    }
}