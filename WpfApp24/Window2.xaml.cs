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
    /// Логика взаимодействия для Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();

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
    }
}