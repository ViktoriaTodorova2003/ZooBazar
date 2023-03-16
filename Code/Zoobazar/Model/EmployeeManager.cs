using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooBazaar.Operations__Persistance_layer_;

namespace ZooBazaar.Model__Business_layer_.Users
{
    public class EmployeeManager
    {
        EmployeeRepository employeeRepository = new EmployeeRepository();

        public void AddEmployee(string email, string password, string position)
        {
            employeeRepository.AddEmployee(email, password, position);
        }

        public void EditEmployee(Employee employee, string email, string password, string position)
        {
            employeeRepository.EditEmployee(employee, email, password, position);
        }

        public List<Employee> GetEmployees()
        {
            return employeeRepository.GetEmployees();
        }

        public void DeleteEmployee(Employee employee)
        {
            employeeRepository.DeleteEmployee(employee);
        }
    }
}
