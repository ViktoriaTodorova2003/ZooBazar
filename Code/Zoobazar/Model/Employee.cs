using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooBazaar.ModelBusinesslayer.Users
{
    public class Employee
    {
        public int Id { get; private set; }
        public string Email { get; private set; }
        public string Name { get; private set; }
        public string password { get; private set; }
        public string Position { get; private set; }
        public string PhoneNumber { get; private set; }
        public int WorkLoad { get; private set; }
        public List<DateOnly> DaysUnavailable { get; private set; } = new List<DateOnly>();
        public bool FirstLogin { get; set; }

        public Employee(int id, string email,string name, string password, string position, string phoneNumber, bool firstLogin) 
        { 
            this.Id = id;
            this.Email = email;
            this.Name = name;
            this.password = password;
            this.Position = position;
            this.PhoneNumber = phoneNumber;
            this.FirstLogin = firstLogin;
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

        public void AddUnavailableDay(DateOnly unavailableDay)
        {
            this.DaysUnavailable.Add(unavailableDay);
        }

        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
