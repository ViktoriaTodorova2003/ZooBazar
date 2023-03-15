using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooBazaar.Model__Business_layer_.Jobs;
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.Operations__Persistance_layer_
{
    internal class EmployeeRepository
    {
        public List<Employee> GetEmployees()
        {
            return null; //TODO pull employees from database
        }

        public void AddEmployee(string email, string password, string position)
        {
            //TODO ADD DATABASE STUFF
        }
        public void EditEmployee(Employee Employee, Employee newEmployeeData)
        {

        }

        public void DeleteEmployee(Employee employee)
        {

        }
    }
}
