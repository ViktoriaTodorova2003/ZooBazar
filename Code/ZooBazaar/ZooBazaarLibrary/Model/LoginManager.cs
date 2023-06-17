using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using ZooBazaar.OperationsPersistancelayer;

namespace ZooBazaar.ModelBusinesslayer.Users
{
    public class LoginManager
    {
        UserRepository userRepository;
        private MD5CryptoServiceProvider MD5;
        static public Employee loggedInEmployee { get; private set; }

        public Employee CheckLogin(string email, string password)
        {
            userRepository = new UserRepository();
            try
            {
                loggedInEmployee = userRepository.CheckLogin(email, HashPassword(password));
                return loggedInEmployee;
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                throw (ex);
            }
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
        public void SendEmail(string adminEmail, string employeeEmail, string password)
        {
            try
            {
                userRepository.SendEmail(adminEmail, employeeEmail, password);
            }
            catch (SmtpException ex)
            {
                throw ex;
            }
        }
    }
}
