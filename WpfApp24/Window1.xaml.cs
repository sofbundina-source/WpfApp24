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
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        AccountData currentUser;
        public Window1(AccountData user)
        {
            InitializeComponent();

            currentUser = user;

            RefreshBooks();
        }

        private void RefreshBooks()
        {
            BooksTable.ItemsSource = null;
            BooksTable.ItemsSource = BookStorage.Books;
        }
        private void  AddBook_Click(object sender, RoutedEventArgs e)
        {
            Window3 window = new Window3();
            window.ShowDialog();

            RefreshBooks();
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            Book selectedBook = BooksTable.SelectedItem as Book;

            if (selectedBook == null)
            {
                MessageBox.Show("Выберите книгу!");
                return;
            }

            Window3 window = new Window3(selectedBook);
            window.ShowDialog();

            RefreshBooks();
        }
        private void ChangePassword_Click(object sender, RoutedEventArgs e)

        {
            Window5 window = new Window5(currentUser);
            window.ShowDialog();
        }

    }

}
