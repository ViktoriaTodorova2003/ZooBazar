using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooBazaar.Model__Business_layer_.Users
{
    internal class LoginManager
    {
        public Employee CurrentEmployee { get; private set; }
        public List<string> positions = new List<string>() { "ProfessionalCaregiver", "SecondaryCaregiver", "Admin" };

        public Employee CheckLogin(string email, string password)
        {
            EmployeeManager employeeManager = new EmployeeManager();    
            foreach(Employee emp in employeeManager.employees)
            {
                if (emp.Email == email && emp.password == password)
                {
                    CurrentEmployee = emp;
                    return emp;
                }
            }
            return null;
        }
    }
}
