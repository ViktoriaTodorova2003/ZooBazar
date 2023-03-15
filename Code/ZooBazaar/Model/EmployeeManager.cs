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
            Employee newEmpoloyeeData = new Employee(employee.Id, email, password, position);
            employeeRepository.EditEmployee(employee, newEmpoloyeeData);
        }

        public Employee GetEmployee(int id)
        {
            foreach (Employee employee in employeeRepository.GetEmployees())
            {
                if (employee.Id == id) { return employee; }
            }
            return null;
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
