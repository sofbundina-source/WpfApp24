using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp24.Classes;

namespace WpfApp24
{
    /// <summary>
    /// Логика взаимодействия для Window4.xaml
    /// </summary>
    public partial class Window4 : Window
    {
        public Window4()
        {
            InitializeComponent();
        }
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (NameBox.Text == "" ||
                LoginBox.Text == "" ||
                PasswordBox.Password == "")
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            var users = AccountFileManager.LoadUsers();

            foreach (AccountData user in users)
            {
                if (user.Login == LoginBox.Text)
                {
                    MessageBox.Show("Такой логин уже существует!");
                    return;
                }
            }
            users.Add(new AccountData(NameBox.Text, LoginBox.Text, PasswordBox.Password,"Client"));
            AccountFileManager.SaveUsers(users);
            MessageBox.Show("Регистрация прошла успешно!");
            Close();
        }
    }
}