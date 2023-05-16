using Microsoft.AspNetCore.Authentication.Cookies;
using ZooBazaar.ModelBusinesslayer.Users;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSession();   ///*r*/
builder.Services.AddRazorPages();

builder.Services.AddScoped<EmployeeManager>();
builder.Services.AddScoped<LoginManager>();

/*// In the ConfigureServices method of Startup.cs
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
	.AddCookie(options =>
	{
		options.LoginPath = "/Login"; // Customize the login path if needed
		options.LogoutPath = "/Logout"; // Customize the logout path if needed
	});*/

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
	.AddCookie(options =>
	{
		options.LoginPath = new PathString("/Login");
		options.LogoutPath = new PathString("/Logout");
	});


builder.Services.AddDistributedMemoryCache(); 

/*builder.Services.AddSession(options =>   //r
{ 
	options.Cookie.Name= "Manul";
	options.IdleTimeout = TimeSpan.FromSeconds(10);
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true; 
});*/

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); //r
app.UseAuthorization(); //r
app.UseSession();


app.MapRazorPages();

app.Run();
