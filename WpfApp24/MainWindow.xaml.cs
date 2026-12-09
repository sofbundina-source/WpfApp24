using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp24.Classes;

namespace WpfApp24
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            List<User> users = new List<User>();

            users.Add(new Employeer
            {
                Name = "Сотрудник",
                Login = "employee",
                Password = "123"
            });

            users.Add(new Client
            {
                Name = "Клиент",
                Login = "client",
                Password = "123"
            });

            foreach (User user in users)
            {
                if (LoginBox.Text == user.Login &&
                    PasswordBox.Password == user.Password)
                {
                    user.LogIn();
                    return;
                }
            }

            MessageBox.Show("Неверный логин или пароль!");
        }
    }
}