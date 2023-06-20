using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Reflection;
using System.Security.Claims;
using System.Text.Json.Serialization;
using ZooBazaar.ModelBusinesslayer.Jobs;

namespace ZooBazaarWeb.Pages
{
    [Authorize]
    public class LandingPageModel : PageModel
    {
        public JobManager jobManager = new JobManager();
        [BindProperty]
        public int Days { get; set; }   
        public bool ErrorMoveTask { get; private set; }
        public int CurrentUserID { get; set; } 
        [BindProperty]
        public int? DoneTaskID { get; set; }
        [BindProperty]
        public int? InfoTaskID { get; set; }
        [BindProperty]
        public string TaskFilter { get; set; }
        [BindProperty]
        public string CardDisplayType { get; set; }
        [BindProperty]
        public string TaskStatus { get; set; }
        [BindProperty]
        public List<Job> AllJobs { get; set; } = new List<Job>();
        [BindProperty]
        public List<Job> TodaysJobs { get; set; } = new List<Job>();
        [BindProperty]
        public List<Job> TomorrowsJobs { get; set; } = new List<Job>();
        [BindProperty]
        public List<Job> ThisWeeksJobs { get; set; } = new List<Job>();
        [BindProperty]
        public Job SelectedJob { get; set; }
        public string TaskSettings { get; set; }


        public void OnGet()
        {
            SetLists();
        }

        public IActionResult OnPost()
        {
            if ((string)Request.Form["TaskStatus"] != null)
            {
                HttpContext.Session.SetString("TaskStatus", Request.Form["TaskStatus"]);              
            }
            TaskFilter = HttpContext.Session.GetString("TaskStatus");         

            if ((string)Request.Form["CardDisplayType"] != null)
            {
                HttpContext.Session.SetString("CardDisplayType", Request.Form["CardDisplayType"]);             
            }
            CardDisplayType = HttpContext.Session.GetString("CardDisplayType");

            if((string)Request.Form["DoneTaskID"] != null)
            {
                HttpContext.Session.SetInt32("DoneTaskID", Convert.ToInt32(Request.Form["DoneTaskID"]));
            }

            if((string)Request.Form["InfoTaskID"] != null)
            {
                HttpContext.Session.SetInt32("InfoTaskID", Convert.ToInt32(Request.Form["InfoTaskID"]));
            }

            if ((string)Request.Form["TaskSettings"] != null)
            {
                HttpContext.Session.SetString("TaskSettings", Convert.ToString(Request.Form["TaskSettings"]));
            }
            TaskSettings = (string)Request.Form["TaskSettings"];

            if ((string)Request.Form["MoveTask"] != null)
            {
                foreach (Job job in jobManager.GetJobs())
                {
                    if(job.Id == HttpContext.Session.GetInt32("InfoTaskID"))
                    {
                        SelectedJob = job;
                        break;
                    }
                }
                if (SelectedJob.Priority != "HIGH")
                {
                    SelectedJob.StartDate = SelectedJob.StartDate.AddDays(Days);
                    SelectedJob.Priority = "HIGH";
                    jobManager.UpdateDate(SelectedJob.Id, SelectedJob.StartDate, SelectedJob.Priority);
                }
                else
                {
                    ErrorMoveTask = true;
                }
            }

   
            SetLists();

            if (HttpContext.Session.GetInt32("DoneTaskID") != null)
            {
                foreach(Job job in jobManager.GetJobs())
                {
                    if(job.Id == DoneTaskID)
                    {
                        job.Status = "Done";
                        jobManager.UpdateStatus(job);
                        ClearLists();
                        SetLists();
                        return Page();
                    }
                }         
            }

            if(HttpContext.Session.GetInt32("InfoTaskID") != null)
            {
                foreach(Job job in jobManager.GetJobs())
                {
                    if(job.Id == InfoTaskID)
                    {
                        SelectedJob = job;
                    }
                }
            }

            return Page();
        }

        public void SetLists()
        {
            var userIdentity = HttpContext.User.Identity as ClaimsIdentity;
            CurrentUserID = Convert.ToInt32(userIdentity.FindFirst("id")?.Value);

            var endOfWeek = DateTime.Today.AddDays(7);

            List<Job> jobs = jobManager.GetJobs();
            foreach (Job job in jobManager.GetJobs())
            {
                if((HttpContext.Session.GetString("TaskSettings") == "ClosedTasks"))
                {
                    TaskSettings = "ClosedTasks";
                    if(job.Status == "Done")
                    {
                        AllJobs.Add(job);
                    }
                }
                if ((HttpContext.Session.GetString("TaskSettings") == "AllTasks"))
                {
                    TaskSettings = "AllTasks";
                    AllJobs.Add(job);
                }
                else
                {
                    if((HttpContext.Session.GetString("TaskSettings") != "ClosedTasks") && HttpContext.Session.GetString("TaskSettings") != "AllTasks")
                    {
                        TaskSettings = "MyTasks";
                        if (job.Assignee.Id == CurrentUserID && job.Status != "Done")
                        {
                            if (job.StartDate == DateTime.Today)
                            {
                                TodaysJobs.Add(job);
                            }
                            if (job.StartDate == DateTime.Today.AddDays(1))
                            {
                                TomorrowsJobs.Add(job);
                            }
                            if (job.StartDate >= DateTime.Today && job.StartDate <= endOfWeek)
                            {
                                ThisWeeksJobs.Add(job);
                            }
                            AllJobs.Add(job);
                        }
                    }
                }
            }
        }

        public void ClearLists()
        {
            AllJobs.Clear();
            TodaysJobs.Clear();
            TomorrowsJobs.Clear();
            ThisWeeksJobs.Clear();
        }
    }
}