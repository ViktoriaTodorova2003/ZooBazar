using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ZooBazaar.Model__Business_layer_.Animals;
using ZooBazaar.Model__Business_layer_.Users;
using ZooBazaar.Operations__Persistance_layer_;

namespace ZooBazaar.Model__Business_layer_.Jobs
{
    public class JobManager
    {
        JobRepository jobRepository = new JobRepository();

        public bool AddJob(DateTime startDate, DateTime endDate, Employee assignedTo, Animal animal, string name, string description, string status)
        {
            bool successfull = jobRepository.AddJob(startDate, endDate, assignedTo, animal, name, description, status);
            if (!successfull)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public void EditJob(Job job)
        {
            jobRepository.EditJob(job);
        }

        public void DeleteJob(Job job)
        {
            jobRepository.DeleteJob(job);
        }

        public List<Job> GetJobs()
        {
            return jobRepository.GetJobs();
        }
    }
}
