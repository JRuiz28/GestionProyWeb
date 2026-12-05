using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GestionProyWeb.Models
{
    public class UserModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int? ID_Role { get; set; }
    }
}