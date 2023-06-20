using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ZooBazaar.ModelBusinesslayer.Users;
using ZooBazaar.Operations;

namespace ZooBazaar.OperationsPersistancelayer
{
    internal class UserRepository
    {
        Employee emp;


        public Employee CheckLogin(string email, string password)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.CreateConnection())
                {
                    string sql = $"SELECT * FROM Employee WHERE Email = '{email}' AND Password = '{password}';";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        emp = new Employee((int)reader["Id"], (string)reader["Email"], (string)reader["Name"], (string)reader["Password"], (string)reader["Position"], (string)reader["PhoneNumber"], (bool)reader["FirstLogin"]);
                    }
                    return emp;
                }
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                throw(ex);
            }
        }

        public bool SendEmail(string adminEmail, string employeeEmail, string password)
        {
            try
            {
                MailMessage message = new MailMessage();
                message.To.Add(employeeEmail);
                message.To.Add(employeeEmail);
                message.From = new MailAddress("503004@student.fontys.nl");
                message.Subject = "New employee account created.";
                message.Body = $"Your admin has created an account for you. If this is incorrect, please reach out to {adminEmail}. \n" +
                    "When logging in for the first time, please recreate your password immediately. \n \n" ;
                message.Body += "\n\nYour accounts email is: " + employeeEmail + "\n" +
                    "Your password is: " + password;

                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
                smtpClient.Credentials = new NetworkCredential("voyagerconformation@gmail.com", "zmjywlqlahqryhap");
                smtpClient.EnableSsl = true;
                smtpClient.Send(message);
                return true;
            }
            catch (SmtpException ex)
            {
                throw ex;
            }
        }
    }
}
