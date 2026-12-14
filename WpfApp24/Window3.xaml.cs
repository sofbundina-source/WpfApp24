using System.Windows;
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
            try
            {
                BookFileManager.SaveBooks(BookStorage.Books);

                MessageBox.Show("Изменения сохранены!");

                Close();
            }
            catch
            {
                MessageBox.Show("Ошибка сохранения файла!");
            }
        }
    }
}