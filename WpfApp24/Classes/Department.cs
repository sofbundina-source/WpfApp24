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
            books = BookStorage.Books;

        }
    }
}
