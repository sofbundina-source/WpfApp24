using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WpfApp24.Classes;

namespace WpfApp24
{
    /// <summary>
    /// Логика взаимодействия для Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        AccountData currentUser;
        public Window2(AccountData user)
        {
            InitializeComponent();

            currentUser = user;

            UpdateBooks();
        }

        private void UpdateBooks()
        {
            BooksList.ItemsSource = null;
            BooksList.ItemsSource = BookStorage.Books;
        }
        private void Update_Click(object sender, RoutedEventArgs e)
        {
            UpdateBooks();

            MessageBox.Show("Список книг обновлён!");
        }
        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            Window5 window = new Window5(currentUser);
            window.ShowDialog();
        }
    }
}