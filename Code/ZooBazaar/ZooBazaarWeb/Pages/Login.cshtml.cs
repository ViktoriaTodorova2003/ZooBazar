using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using ZooBazaar.ModelBusinesslayer.Users;
using Microsoft.AspNetCore.Identity;

namespace ZooBazaarWeb.Pages
{
	public class LoginModel : PageModel
	{
		EmployeeManager employeeManager;
		LoginManager loginManager;



		public LoginModel(LoginManager loginManager, EmployeeManager employeeManager)
		{
			this.loginManager = loginManager;
			this.employeeManager = employeeManager;
		}

		[BindProperty]
		public Employee Employee { get; set; }

		public void OnGet()
		{
		}

		public IActionResult OnPost()
		{
			Console.WriteLine("---------" + this.Employee.Email);
			Employee loggedinEmployee = this.loginManager.CheckLogin(this.Employee.Email, this.Employee.password);
			if (loggedinEmployee != null)
			{
				Console.WriteLine($"You have logged in as {Employee.Email}");

				List<Claim> claims = new List<Claim>();
				claims.Add(new Claim(ClaimTypes.Name, loggedinEmployee.Email));
				claims.Add(new Claim("id", loggedinEmployee.Id.ToString()));

				var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
				HttpContext.SignInAsync(new ClaimsPrincipal(claimsIdentity));
				return new RedirectToPageResult("/Tasks");

			}
			else
			{
				Console.WriteLine("Unsuccesful log in");
				return new RedirectToPageResult("/Login");
			}
		}
	}
}
