using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZooBazaar.ModelBusinesslayer;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaarWeb.Pages
{
    public class SettingsModel : PageModel
    {
        [BindProperty]
        public Employee Employee { get; set; }
        public bool DarkMode { get; set; }
       
        public void OnGet()
        {
        }
        public void OnPost() 
        {
            
        }

    }
}
