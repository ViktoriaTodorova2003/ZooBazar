using System.Data;
using System.Data.SqlClient;
using System.Text;
using ZooBazaar.Exceptions;
using ZooBazaar.ModelBusinesslayer.Users;
using ZooBazaar.Operations;

namespace ZooBazaar.OperationsPersistancelayer
{
    internal class EmployeeRepository
    {
        public List<Employee> GetEmployees()
        {
            List<Employee> employees = new List<Employee>();
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "SELECT Employee.*, [Availability].UnavailableDay FROM Employee LEFT JOIN [Availability] ON Employee.Id = [Availability].EmployeeId";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    // If the employee has already been added, add the UnavailableDay to that employee.
                    if (employees.Any(x => x.Id == dr.GetInt32("Id")))
                    {
                        foreach (Employee employee in employees)
                        {
                            if (employee.Id == dr.GetInt32("Id"))
                            {
                                employee.AddUnavailableDay(DateOnly.FromDateTime(dr.GetDateTime("UnavailableDay")));
                            }
                        }
                    }

                    // If employee hadn't yet been added, add the employee to employees.
                    else
                    {
                        Employee employee = new Employee(
                            dr.GetInt32("Id"),
                            dr.GetString("Email"),
                            dr.GetString("Name"),
                            dr.GetString("Password"),
                            dr.GetString("Position"),
                            dr.GetString("PhoneNumber"),
                            dr.GetBoolean("FirstLogin"));
                        
                        if (!dr.IsDBNull("UnavailableDay"))
                        {
                            employee.AddUnavailableDay(DateOnly.FromDateTime(dr.GetDateTime("UnavailableDay")));
                        }

                        employees.Add(employee);
                    }
                }
            }
            return employees;
        }

        public Employee GetEmployee(int id)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                Employee employee = null;
                string sql = "SELECT Employee.*, [Availability].UnavailableDay FROM Employee LEFT JOIN [Availability] ON Employee.Id = [Availability].EmployeeId WHERE Employee.Id=@Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("Id", id);
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    if(employee is null)
                    {
                        employee = new Employee(
                        dr.GetInt32("Id"),
                        dr.GetString("Email"),
                        dr.GetString("Name"),
                        dr.GetString("Password"),
                        dr.GetString("Position"),
                        dr.GetString("PhoneNumber"),
                        dr.GetBoolean("FirstLogin"));
                        employee.AddUnavailableDay(DateOnly.FromDateTime(dr.GetDateTime("UnavailableDay")));
                    }
                    else
                    {
                        employee.AddUnavailableDay(DateOnly.FromDateTime(dr.GetDateTime("UnavailableDay")));
                    }
                }
                
                if (employee != null)
                {
                    return employee;
                }
                else
                {
                    throw new EmployeesNotFoundException();
                }
            }
        }

        public void AddEmployee(string email, string password, string position, string name, string phoneNumber)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "INSERT INTO Employee(Email, Password, Position, Name, PhoneNumber, FirstLogin) VALUES(@Email, @Password, @Position, @Name, @Phone, @FirstLogin)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("Email", email);
                cmd.Parameters.AddWithValue("Password", password);
                cmd.Parameters.AddWithValue("Position", position);
                cmd.Parameters.AddWithValue("Name", name);
                cmd.Parameters.AddWithValue("Phone", phoneNumber);
                cmd.Parameters.AddWithValue("FirstLogin", true);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public int EditEmployee(int id, string newEmail, string newPassword, string newPosition, string newName, string newPhone)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "UPDATE Employee SET Email=@Email, Password=@Password, Position=@Position, Name=@Name, PhoneNumber=@Phone WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("Id", id);
                cmd.Parameters.AddWithValue("Email", newEmail);
                cmd.Parameters.AddWithValue("Password", newPassword);
                cmd.Parameters.AddWithValue("Position", newPosition);
                cmd.Parameters.AddWithValue("Name", newName);
                cmd.Parameters.AddWithValue("Phone", newPhone);
                conn.Open();
                int result = cmd.ExecuteNonQuery();
                return result;
            }
        }

        public int FirstLoginComplete(int id)
        {
            using (SqlConnection conn = DatabaseConnection.CreateConnection())
            {
                string sql = "UPDATE Employee SET FirstLogin=@FirstLogin WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("Id", id);
                cmd.Parameters.AddWithValue("FirstLogin", true);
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
