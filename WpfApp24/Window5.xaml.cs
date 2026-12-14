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
    /// Логика взаимодействия для Window5.xaml
    /// </summary>
    public partial class Window5 : Window
    {
        AccountData currentUser;
        public Window5(AccountData user)
        {
            InitializeComponent();

            currentUser = user;
        }
        private void SavePassword_Click(object sender, RoutedEventArgs e)
        {
            if (OldPasswordBox.Password != currentUser.Password)
            {
                MessageBox.Show("Старый пароль введён неправильно!");
                return;
            }
            if (NewPasswordBox.Password == "")
            {
                MessageBox.Show("Введите новый пароль!");
                return;
            }
            var users = AccountFileManager.LoadUsers();

            foreach (AccountData user in users)
            {
                if (user.Login == currentUser.Login)
                {
                    user.Password = NewPasswordBox.Password;
                    currentUser.Password = NewPasswordBox.Password;
                    break;
                }
            }

            AccountFileManager.SaveUsers(users);
            MessageBox.Show("Пароль успешно изменён!");
            Close();
        }
    }
}
