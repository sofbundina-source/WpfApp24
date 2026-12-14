using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp24.Classes
{
    public class AccountData
    {
        public string Name { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public AccountData()
        { 
        }
        public AccountData(string name, string login,
            string password, string role)
        {
            Name = name;
            Login = login;
            Password = password;
            Role = role;
        }
    }
}
