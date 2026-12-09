using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp24.Classes
{
    internal class Department
    {
        public string Name { get; private set; }
        public string Address { get; private set; }
        public List<Book> books { get; private set; }

        public Department(string name, string address)
        {
            Name = name;
            Address = address;

            books = new List<Book>();

            books.Add(new Book("Мастер и Маргарита",
                "Роман о добре и зле", "Булгаков"));

            books.Add(new Book("Война и мир",
                "Роман о войне и жизни", "Толстой"));

            books.Add(new Book("Отцы и дети",
                "Роман о поколениях", "Тургенев"));

            books.Add(new Book("Преступление и наказание",
                "Роман о преступлении", "Достоевский"));
        }
    }
}
