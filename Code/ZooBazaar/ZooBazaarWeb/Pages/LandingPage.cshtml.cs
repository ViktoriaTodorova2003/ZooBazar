using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZooBazaar.Model__Business_layer_.Jobs;

namespace ZooBazaarWeb.Pages
{
    public class LandingPageModel : PageModel
    {

        public JobManager jobManager = new JobManager();

        [BindProperty]
        public List<Job> Job { get; set; }

        public void OnGet()
        {
            Job = jobManager.GetJobs();
        }
    }
}
