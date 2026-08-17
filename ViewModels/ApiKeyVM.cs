using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cadastral.ViewModels
{
    public class ApiKeyVM
    {

        public ApiKeyVM()
        {
            Username = "";
            Status = "";
            time = DateTime.Now;
            Roles = new List<string>();
        }

        public ApiKeyVM(string username, string status, string ipAddress)
            : this()
        {
            Username = username;
            Status = status;
            IpAddress = ipAddress;
            time = DateTime.Now;
            Roles.Add("User");
        }

        public string Username { get; set; }
        public string Status { get; set; }
        public string IpAddress { get; set; }
        public List<string> Roles { get; set; }

        public DateTime time { get; set; }
    }
}
