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
    /// Логика взаимодействия для Window3.xaml
    /// </summary>
    public partial class Window3 : Window
    {
        Book selectedBook;
        public Window3()
        {
            InitializeComponent();
        }

        public Window3(Book book)
        {
            InitializeComponent();

            selectedBook = book;

            TitleBox.Text = book.Title;
            DescriptionBox.Text = book.Description;
            AuthorBox.Text = book.Author;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (TitleBox.Text == "" ||
                DescriptionBox.Text == "" ||
                AuthorBox.Text == "")
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (selectedBook == null)
            {
                BookStorage.Books.Add(new Book(
                    TitleBox.Text,
                    DescriptionBox.Text,
                    AuthorBox.Text));
            }
            else
            {
                selectedBook.Title = TitleBox.Text;
                selectedBook.Description = DescriptionBox.Text;
                selectedBook.Author = AuthorBox.Text;
            }

            MessageBox.Show("Изменения сохранены!");

            Close();
        }
    }
}