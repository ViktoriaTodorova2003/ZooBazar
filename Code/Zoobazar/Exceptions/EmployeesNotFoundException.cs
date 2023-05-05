using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooBazaar.Exceptions
{
    public class EmployeesNotFoundException : Exception
    {
        public EmployeesNotFoundException() : base("The requested employee(s) could not be found.")
        {
        }

        public EmployeesNotFoundException(string message) : base(message)
        {
        }

        public EmployeesNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }

}
