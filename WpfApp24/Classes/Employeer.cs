using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfApp24.Classes
{
    internal class Employeer : User
    {
        public override void LogIn()
        {
            Window1 window = new Window1();
            window.Show();

            Application.Current.MainWindow.Hide();
        }
    }
}
