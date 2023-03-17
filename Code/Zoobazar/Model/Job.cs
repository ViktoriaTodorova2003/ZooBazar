using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.Model__Business_layer_.Jobs
{
    public class Job
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Location { get; set; }
        public Employee Assignee { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public Job() 
        {

        }

        public override string ToString()
        {
            return $"{Name}, {Description}";
        }
    }
}
