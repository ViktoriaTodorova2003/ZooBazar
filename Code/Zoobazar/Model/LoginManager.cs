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
        UserRepository userRepository;
        private MD5CryptoServiceProvider MD5;
        public string[] positions = new string[3] { "ProfessionalCaregiver", "SecondaryCaregiver", "Admin" };

        public Employee CheckLogin(string email, string password)
        {
            userRepository = new UserRepository();
            return userRepository.CheckLogin(email, HashPassword(password));
        }

        public string HashPassword(string password)
        {
            using (MD5 = new MD5CryptoServiceProvider())
            {
                UTF8Encoding utf8Encoding = new UTF8Encoding();
                byte[] passwordBytes = utf8Encoding.GetBytes(password);
                byte[] passwordBytesArray = MD5.ComputeHash(passwordBytes);
                return Convert.ToBase64String(passwordBytesArray);
            }
        }
    }
}
