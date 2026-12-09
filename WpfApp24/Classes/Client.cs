using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfApp24.Classes
{
    internal class Client : User
    {
        public override void LogIn()
        {
            Window2 window = new Window2();
            window.Show();

            Application.Current.MainWindow.Hide();
        }
    }
}
