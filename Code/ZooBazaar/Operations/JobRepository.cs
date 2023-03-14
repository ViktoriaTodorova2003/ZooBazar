using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZooBazaar.Model__Business_layer_.Jobs;
using ZooBazaar.Model__Business_layer_.Users;

namespace ZooBazaar.Operations__Persistance_layer_
{
    public class JobRepository
    {
        public List<Job> GetJobs()
        {
            return null; //TODO pull tasks from database
        }

        public void AddJob(DateTime startDate, DateTime endDate, Employee assignedTo, string location, string name, string description, string status)
        {
            //TODO ADD JOB DATABASE STUFF
        }
        public void EditJob(Job job)
        {

        }

        public void DeleteJob(Job job)
        {

        }
    }
}
