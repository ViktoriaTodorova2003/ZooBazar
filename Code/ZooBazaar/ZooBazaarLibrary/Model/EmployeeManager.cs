using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ZooBazaar.OperationsPersistancelayer;

namespace ZooBazaar.ModelBusinesslayer.Users
{
    public class EmployeeManager
    {
        EmployeeRepository employeeRepository = new EmployeeRepository();
        LoginManager loginManager = new LoginManager();
       

		

		public void AddEmployee(string email, string password, string position, string name, string phoneNumber)
        {
            employeeRepository.AddEmployee(email, loginManager.HashPassword(password), position, name, phoneNumber);
        }

        public bool EditEmployee(int id, string email, string password, string position, string name, string phoneNumber)
        {
            int result = employeeRepository.EditEmployee(id, email, loginManager.HashPassword(password), position, name, phoneNumber);
            if(result == 0)
            {
                return false;
            }
            else
            {
                return true;
            }

        }

        public List<Employee> GetEmployees()
        {
            return employeeRepository.GetEmployees();
        }

        public void DeleteEmployee(Employee employee)
        {
            employeeRepository.DeleteEmployee(employee);
        }


		public Employee? AuthenticateEmployee(string email, string password)
		{
		    /*Dictionary<string, string> employeeString = employeeRepository.Get(email);
		    if (employeeString == null *//*|| !BCrypt.Net.BCrypt.Verify(password, employeeString["Password"].ToString())*//*)
		    {
			    return null;
		    }
		    return new Employee(int.Parse(employeeString["Id"]), employeeString["Email"], employeeString["Password"], employeeString["Position"], employeeString["Name"], employeeString["PhoneNumber"]);*/
		    return null;
		}

        
	}
}
