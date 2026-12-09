using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp24.Classes
{
    internal abstract class User : Account
    {
        public string Name { get; set; }
        public abstract void LogIn();
        public void Logout()
        {
            new MainWindow().Show();
        }
    }
}

