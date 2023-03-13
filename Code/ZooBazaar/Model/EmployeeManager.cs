using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooBazaar.Model__Business_layer_.Users
{
    internal class EmployeeManager
    {
        public List<Employee> employees { get; private set; } = new List<Employee>();

        public Employee AddEmployee(int id, string email, string password, string position)
        {
            Employee employee = new Employee(id, email, password, position);
            employees.Add(employee);
            return employee;
        }

        public Employee GetEmployee(int id)
        {
            foreach (Employee employee in this.employees)
            {
                if (employee.Id == id) { return employee; }
            }
            return null;
        }

        public bool RemoveEmployee(int id)
        {
            foreach (Employee employee in this.employees)
            {
                if (employee.Id == id) 
                { 
                    this.employees.Remove(employee);
                    return true;
                }
            }
            return false;
        }
    }
}
