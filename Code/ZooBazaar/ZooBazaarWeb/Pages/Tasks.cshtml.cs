using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Reflection;
using ZooBazaar.Model__Business_layer_.Jobs;

namespace ZooBazaarWeb.Pages
{
    public class LandingPageModel : PageModel
    {
        public JobManager jobManager = new JobManager();
        public int CurrentUserID { get; set; } // ToDo: implement when login works
        [BindProperty]
        public string TaskFilter { get; set; }
        [BindProperty]
        public string CardDisplayType { get; set; }
        [BindProperty]
        public List<Job> AllJobs { get; set; } = new List<Job>();
        [BindProperty]
        public List<Job> TodaysJobs { get; set; } = new List<Job>();
        [BindProperty]
        public List<Job> TomorrowsJobs { get; set; } = new List<Job>();
        [BindProperty]
        public List<Job> ThisWeeksJobs { get; set; } = new List<Job>();

        public void OnGet()
        {
            // Remove when login works:
            CurrentUserID = 36;

            foreach (Job job in jobManager.GetJobs())
            {
                if (job.Assignee.Id == CurrentUserID)
                {
                    AllJobs.Add(job);                    
                }
            }
        }

        public void OnPost()
        {
            // Remove when login works:
            CurrentUserID = 36;

            TaskFilter = Request.Form["TaskStatus"];

            CardDisplayType = Request.Form["CardDisplayType"];

            foreach (Job job in jobManager.GetJobs())
            {
                if (job.Assignee.Id == CurrentUserID)
                {
                    if (job.EndDate == DateTime.Today)
                    {
                        TodaysJobs.Add(job);
                    }
                    if (job.EndDate == DateTime.Today.AddDays(1))
                    {
                        TomorrowsJobs.Add(job);
                    }
                    if (job.EndDate == DateTime.Today.AddDays(7))
                    {
                        ThisWeeksJobs.Add(job);
                    }
                    else
                    {
                        AllJobs.Add(job);
                    }
                }
            }
        }
    }
}