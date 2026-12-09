using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp24.Classes
{
    internal class ArtDirector : User
    {
        public override void LogIn()
        {
            new MainWindow().Show();
        }
    }
}
