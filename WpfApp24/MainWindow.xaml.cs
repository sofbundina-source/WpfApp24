using System.Windows;
using System.Windows.Controls;
using WpfApp24.Classes;

namespace WpfApp24
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<AccountData> users;
        public MainWindow()
        {
            InitializeComponent();

            users = AccountFileManager.LoadUsers();

            if (users.Count == 0)
            {
                users.Add(new AccountData("Сотрудник", "employee", "123", "Employee"));
                AccountFileManager.SaveUsers(users);
            }
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            foreach (AccountData user in users)
            {
                if (LoginBox.Text == user.Login &&
                    PasswordBox.Password == user.Password)
                {
                    if (user.Role == "Employee")
                    {
                        Window1 window = new Window1(user);
                        window.Show();
                    }
                    else
                    {
                        Window2 window = new Window2(user);
                        window.Show();
                    }
                    Hide();
                    return;
                }
            }
            MessageBox.Show("Неверный логин или пароль!");
        }
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            Window4 window = new Window4();
            window.ShowDialog();
            users = AccountFileManager.LoadUsers();
        }
    }
}