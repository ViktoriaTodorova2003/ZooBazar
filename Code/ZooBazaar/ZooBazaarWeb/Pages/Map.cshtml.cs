using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ZooBazaarWeb.Pages
{
    public class MapModel : PageModel
    {
		public string Zone { get; set; }
		public string currentDomain { get; set; }

		[BindProperty]
		public string SelectedOption { get; set; }

		public void OnGet()
        {
			int x = 1, y = 1;

			if (!String.IsNullOrEmpty(HttpContext.Request.Query["x"]))
			{
				x = Int32.Parse(HttpContext.Request.Query["x"]);
			}

			if (!String.IsNullOrEmpty(HttpContext.Request.Query["y"]))
			{
				y = Int32.Parse(HttpContext.Request.Query["y"]);
			}
			if (!String.IsNullOrEmpty(HttpContext.Request.Query["currentDomain"]))
			{
				this.currentDomain = HttpContext.Request.Query["currentDomain"];
			}

			int x1 = x + 1;
			int y1 = y + 1;

			this.Zone = "grid-area: " + x + " / " + y + " / " + x1 + " / " + y1;
		}

		public IActionResult OnPost() 
		{
			if (SelectedOption == "marine_mammals")
			{
				return new RedirectToPageResult("/Map", new { x = 3, y = 12 }) ;
			}
			else if (SelectedOption == "marine_other")
			{
				return new RedirectToPageResult("/Map", new { x = 5, y = 12, currentDomain = SelectedOption });
			}
			else if (SelectedOption == "primates")
			{
				return new RedirectToPageResult("/Map", new { x = 3, y = 15 });
			}
			else if (SelectedOption == "cats")
			{
				return new RedirectToPageResult("/Map", new { x = 2, y = 6 });
			}
			else if (SelectedOption == "reptiles")
			{
				return new RedirectToPageResult("/Map", new { x = 4, y = 18 });
			}
			else if (SelectedOption == "birds")
			{
				return new RedirectToPageResult("/Map", new { x = 4, y = 7 });
			}
			else if (SelectedOption == "large_land_mammals")
			{
				return new RedirectToPageResult("/Map", new { x = 4, y = 12 });
			}
			else if (SelectedOption == "small_land_mammals")
			{
				return new RedirectToPageResult("/Map", new { x = 5, y = 17 });
			}
			else
			{
				return Page();
			}
		}
    }
}
