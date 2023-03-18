using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ZooBazaar.Model__Business_layer_.Jobs;
using ZooBazaar.Model__Business_layer_.Users;
using ZooBazaar.Operations;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ZooBazaar.Operations__Persistance_layer_
{
    internal class EmployeeRepository
    {
        public List<Employee> GetEmployees()
        {
            List<Employee> employees = new List<Employee>();
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "SELECT * FROM Employee";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Employee employee = new Employee(
                        dr.GetInt32("Id"),
                        dr.GetString("Email"),
                        dr.GetString("Name"),
                        dr.GetString("Password"),
                        dr.GetString("Position"));
                    employees.Add(employee);
                }
            }
            return employees;
        }

        public void AddEmployee(string email, string password, string position, string name)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "INSERT INTO Employee(Email, Password, Position, Name) VALUES(@Email, @Password, @Position, @Name)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("Email", email);
                cmd.Parameters.AddWithValue("Password", password);
                cmd.Parameters.AddWithValue("Position", position);
                cmd.Parameters.AddWithValue("Name", name);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public int EditEmployee(int id, string newEmail, string newPassword, string newPosition, string newName)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "UPDATE Employee SET Email=@Email, Password=@Password, Position=@Position, Name=@Name WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("Id", id);
                cmd.Parameters.AddWithValue("Email", newEmail);
                cmd.Parameters.AddWithValue("Password", newPassword);
                cmd.Parameters.AddWithValue("Position", newPosition);
                cmd.Parameters.AddWithValue("Name", newName);
                conn.Open();
                int result = cmd.ExecuteNonQuery();
                return result;
            }
        }

        public void DeleteEmployee(Employee employee)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "DELETE FROM Employee WHERE Id=Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("Id", employee.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
