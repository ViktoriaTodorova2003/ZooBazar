using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;
using ZooBazaar.Operations__Persistance_layer_;

namespace ZooBazaar.Model__Business_layer_.Users
{
    internal class LoginManager
    {
        UserRepository userRepository = new UserRepository();
        public string CurrentEmployeePosition { get; set; }

        public string[] positions = new string[3] { "ProfessionalCaregiver", "SecondaryCaregiver", "Admin" };

        public bool CheckLogin(string email, string password)
        {
            bool result = userRepository.CheckLogin(email, HashPassword(password));
            if (result)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string HashPassword(string password)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(password);
            SHA256 sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(inputBytes);
            string hashString = BitConverter.ToString(hashBytes);
            return hashString;
        }
    }
}
