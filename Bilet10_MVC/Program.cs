using Bilet10_MVC.DAL;
using Microsoft.EntityFrameworkCore;

namespace Bilet10_MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<SolutionDbContext>(options =>
            {
                options.UseSqlServer("Server = localhost\\SQLEXPRESS02; Database = SolutionDB; Trusted_Connection = True;TrustServerCertificate=True;");

            });
            var app = builder.Build();

            app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
          );

            app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}"
          );
            app.UseStaticFiles();
            app.Run();
        }
    }
}
