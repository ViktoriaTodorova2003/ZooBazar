using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooBazaar.OperationsPersistancelayer;

namespace ZooBazaar.ModelBusinesslayer.Users
{
    public class EmployeeManager
    {
        EmployeeRepository employeeRepository = new EmployeeRepository();
        LoginManager loginManager = new LoginManager();
        public Employee loggedInEmployee;

        //-----------------------------------------------

		public void SetLoggedInEmployee(Employee e)
		{
			loggedInEmployee = e;
		}

		public Employee GetLoggedInEmployee()
		{
			return loggedInEmployee;
		}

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

        public void FirstLoginFinished(Employee employee)
        {
            employeeRepository.FirstLoginComplete(employee.Id);
        }
    }
}
