using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooBazaar.Model__Business_layer_.Users;
using ZooBazaar.Operations;

namespace ZooBazaar.Operations__Persistance_layer_
{
    internal class UserRepository
    {
        LoginManager loginManager = new LoginManager(); 


        public bool CheckLogin(string email, string password)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = $"SELECT * FROM Employee WHERE email = '{email}' AND password = '{password};";
                SqlCommand cmd = new SqlCommand(sql, conn);
                //   conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    loginManager.CurrentEmployeePosition = (string)(reader["Position"]);
                    return true;
                }
                return false;
            }
        }
    }
}
