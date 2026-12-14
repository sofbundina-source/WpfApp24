using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace WpfApp24.Classes
{
    internal class BookFileManager
    {
        private static string filePath = "books.xml";
        public static void SaveBooks(List<Book> books)

        {
            XmlSerializer serializer =
                new XmlSerializer(typeof(List<Book>));
            using (FileStream file = new FileStream(filePath, FileMode.Create))
            {
                serializer.Serialize(file, books);
            }
        }
        public static List<Book> LoadBooks()
        {
            if (!File.Exists(filePath))
                return null;
            XmlSerializer serializer = new XmlSerializer(typeof(List<Book>));
            using (FileStream file = new FileStream(filePath, FileMode.Open))
            { 
                return (List<Book>)serializer.Deserialize(file);
            }
        }
    }
}