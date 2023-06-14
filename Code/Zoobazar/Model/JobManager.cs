using ZooBazaar.ModelBusinesslayer.Animals;
using ZooBazaar.ModelBusinesslayer.Users;
using ZooBazaar.OperationsPersistancelayer;

namespace ZooBazaar.ModelBusinesslayer.Jobs
{
    public class JobManager
    {
        JobRepository jobRepository = new JobRepository();

        public bool AddJob(DateTime startDate, int hours ,string name, string description, string status, string priority)
        {
            bool successfull = jobRepository.AddJob(startDate, hours, name, description, status, priority);
            if (!successfull)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public void EditJob(DateTime startDate, Employee assignedTo, Animal animal, string name, string description, string status, string jobName, int interval /*string priority*/)
        {
            jobRepository.EditJob(startDate, assignedTo, animal, name, description, status, jobName, interval /*priority*/);
        }

        public void DeleteJob(Job job)
        {
            jobRepository.DeleteJob(job);
        }

        public List<Job> GetJobs()
        {
            return jobRepository.GetAllJobs();
        }

        public List<Job> GetUnclaimedJobs()
        {
            return jobRepository.GetUnclaimedJobs();
        }
        
        public void UpdateStatus(int id, string status)
        {
            jobRepository.EditStatus(id, status);
        }

        public void UpdateDate(int id, DateTime date, string priority)
        {
            jobRepository.EditDate(id, date, priority);
        }

        public string GetInfo(Job job)
        {
            return $"ID {job.Id}: {job.Name} - Animal: {job.Animal.name}. Start date: {job.StartDate.ToShortDateString()}";
        }
    }
}
