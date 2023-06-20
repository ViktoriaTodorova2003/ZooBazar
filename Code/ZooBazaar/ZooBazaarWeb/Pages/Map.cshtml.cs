using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ZooBazaarWeb.Pages
{
    public class MapModel : PageModel
    {
		public string Zone { get; set; }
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

			int x1 = x + 1;
			int y1 = y + 1;

			this.Zone = "grid-area: " + x + " / " + y + " / " + x1 + " / " + y1;
		}
    }
}
