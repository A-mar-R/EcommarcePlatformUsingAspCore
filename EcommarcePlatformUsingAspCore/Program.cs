using EcommarcePlatformUsingAspCore.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

builder.Services.AddSession();


builder.Services.AddDbContext<EcommarceDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("dbcs"));
});

var app = builder.Build();
app.UseStaticFiles();
app.UseSession();
app.MapControllerRoute(
    name:"default",
    pattern:"{controller=Home}/{action=Login}"
    );



app.Run();
