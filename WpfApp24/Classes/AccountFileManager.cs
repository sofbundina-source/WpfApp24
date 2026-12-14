using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace WpfApp24.Classes
{
    internal class AccountFileManager
    {
        private static string filePath = "users.xml";
        public static List<AccountData> LoadUsers()
        {
            if (!File.Exists(filePath))
                return new List<AccountData>();

            XmlSerializer serializer =
                new XmlSerializer(typeof(List<AccountData>));

            using (FileStream file = new FileStream(
                filePath, FileMode.Open))
            {
                return (List<AccountData>)serializer.Deserialize(file);
            }
        }
        public static void SaveUsers(List<AccountData> users)
        {
            XmlSerializer serializer =
                new XmlSerializer(typeof(List<AccountData>));

            using (FileStream file = new FileStream(
                filePath, FileMode.Create))
            {
                serializer.Serialize(file, users);
            }
        }
    }
}




