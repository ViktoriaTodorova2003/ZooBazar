using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooBazaar.ModelBusinesslayer.Users
{
    public class Employee
    {
        public int Id { get;  set; }
        public string Email { get;  set; }
        public string Name { get;  set; }
        public string Password { get;  set; }
        public string Position { get;  set; }
        public string PhoneNumber { get;  set; }
        public bool FirstLogin { get; set; }

        public Employee(int id, string email,string name, string password, string position, string phoneNumber, bool firstLogin) 
        { 
            this.Id = id;
            this.Email = email;
            this.Name = name;
            this.Password = password;
            this.Position = position;
            this.PhoneNumber = phoneNumber;
            this.FirstLogin = firstLogin;
        }

        public Employee()
        {

        }

        public void ChangeEmail(string newEmail) 
        {
            this.Email = newEmail;
        }

        public void ChangePassword(string newPassword)
        {
            this.Password = newPassword;
        }

        public void ChangePosition(string newPosition)
        {
            this.Position = newPosition;
        }

        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
