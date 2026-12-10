using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace WpfApp24.Classes
{
    internal static class BookStorage
    {
        public static  List<Book> Books = new List<Book>()
        {
            new Book("Мастер и Маргарита", "Роман о добре и зле", "Булгаков"),
            new Book("Война и мир", "Роман о войне и жизни", "Толстой"),
            new Book("Отцы и дети", "Роман о поколениях", "Тургенев"),
            new Book("Преступление и наказание", "Роман о преступлении", "Достоевский")
        };

    }
}
