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
        public MainWindow()
        {
            InitializeComponent();

            List <Book> savedBooks = BookFileManager.LoadBooks();

            if (savedBooks != null)
            {
                BookStorage.Books.Clear();
                BookStorage.Books.AddRange(savedBooks);
            }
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