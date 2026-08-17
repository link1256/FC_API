using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Threading.Tasks;

namespace Cadastral.ViewModels
{
    public class LoginViewModel
    {
        public LoginViewModel()
        {
            Username = "";
            Password = new SecureString();
            time = DateTime.Now;
            Roles = new List<string>();
        }

        public LoginViewModel(string username, SecureString password, string ipAddress)
            : this()
        {
            Username = username;
            Password = password;
            IpAddress = ipAddress;
            time = DateTime.Now;
            Roles.Add("User");
        }

        public string Username { get; set; }
        public SecureString Password { get; set; }
        public string IpAddress { get; set; }
        public List<string> Roles { get; set; }

        public DateTime time { get; set; }
    }
}
