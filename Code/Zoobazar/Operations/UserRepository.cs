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
        Employee emp;


        public Employee CheckLogin(string email, string password)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = $"SELECT * FROM Employee WHERE Email = '{email}' AND Password = '{password}';";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    emp = new Employee((int)reader["Id"], (string)reader["Email"], (string)reader["Password"], (string)reader["Position"], (string)reader["Name"]);
                }
                return emp;
            }
        }
    }
}
