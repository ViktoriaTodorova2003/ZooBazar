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
                    Employee employee = new Employee(dr.GetInt32("Id"), dr.GetString("Email"), dr.GetString("Password"), dr.GetString("Position"));
                    employees.Add(employee);
                }
            }
            return employees;
        }

        public void AddEmployee(string email, string password, string position)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "INSERT INTO Employee(Email, Password, Position) VALUES(@Email, @Password, @Position)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("Email", email);
                cmd.Parameters.AddWithValue("Password", password);
                cmd.Parameters.AddWithValue("Position", position);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void EditEmployee(Employee employeeToEdit, string newEmail, string newPassword, string newPosition)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "UPDATE Employee SET Email=@Email, Password=@Password, Position=@Position WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("Id", employeeToEdit);
                cmd.Parameters.AddWithValue("Email", newEmail);
                cmd.Parameters.AddWithValue("Password", newPassword);
                cmd.Parameters.AddWithValue("Position", newPosition);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EditEmployee(int employeeId, string newEmail, string newPassword, string newPosition)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "UPDATE Tasks SET StartDate=@StartDate, EndDate=@EndDate, AssignedTo=@AssignedTo, Location=@Location, Name=@Name, Description=@Description, Status=@Status WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("Id", employeeId);
                cmd.Parameters.AddWithValue("Email", newEmail);
                cmd.Parameters.AddWithValue("Password", newPassword);
                cmd.Parameters.AddWithValue("Position", newPosition);
                conn.Open();
                cmd.ExecuteNonQuery();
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

        public void DeleteEmployee(int employeeId)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "DELETE FROM Employee WHERE Id=Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("Id", employeeId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
