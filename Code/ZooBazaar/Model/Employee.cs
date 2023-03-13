using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooBazaar.Model__Business_layer_.Users
{
    internal class Employee
    {
        public int Id { get; private set; }
        public string Email { get; private set; }
        private string password { get; set; }
        public string Position { get; private set; }

        public Employee(int id, string email, string password, string position) 
        { 
            this.Id = id;
            this.Email = email;
            this.password = password;
            this.Position = position;
        }

        public void ChangeEmail(string newEmail) 
        {
            this.Email = newEmail;
        }

        public void ChangePassword(string newPassword)
        {
            this.password = newPassword;
        }

        public void ChangePosition(string newPosition)
        {
            this.Position = newPosition;
        }

        public bool ValidateLogin(string email, string password)
        {
            if (email == this.Email && password == this.password)
            {
                return true;
            }
            else { return false; }
        }
    }
}
