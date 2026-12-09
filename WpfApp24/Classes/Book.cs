using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp24.Classes
{
    internal class Book
    {
        public string Title { get; private set; }
        public string Description { get; private set; }
        public string Author { get; private set; }

        public Book(string title, string description, string author)
        {
            Title = title;
            Description = description;
            Author = author;
        }
    }
}
