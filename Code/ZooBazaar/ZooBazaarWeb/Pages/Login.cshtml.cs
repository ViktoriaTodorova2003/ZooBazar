using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using ZooBazaar.ModelBusinesslayer.Users;

namespace ZooBazaarWeb.Pages
{
    public class LoginModel : PageModel
    {
		EmployeeManager employeeManager;
		[BindProperty]
		public Employee Employee { get; set; }

		public void OnGet()
        {
        }

		public void OnPost()
		{

		}
	}
}
