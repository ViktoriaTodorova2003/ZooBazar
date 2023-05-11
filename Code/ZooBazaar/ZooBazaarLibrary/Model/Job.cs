using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooBazaar.ModelBusinesslayer.Users;
using ZooBazaar.ModelBusinesslayer.Animals;

namespace ZooBazaar.ModelBusinesslayer.Jobs
{
    public class Job
    {
        public int Id { get; set; }
        public Animal Animal { get; set; } // TODO: Add to database
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Employee Assignee { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }

        public Job() 
        {

        }

        public override string ToString()
        {
            return $"{Name}, Assigned animal: {Animal.name}, Deadline: {DateOnly.FromDateTime(EndDate)}, Priority: {Priority}";
        }
    }
}
