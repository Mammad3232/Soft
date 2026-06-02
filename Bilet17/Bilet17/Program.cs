using Bilet17.DAL;
using Microsoft.EntityFrameworkCore;

namespace Bilet17
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer("Server=.\\SQLEXPRESS;Database=SoftLanding;Trusted_Connection=True;TrustServerCertificate=True;");

            });
            var app = builder.Build(); 
            app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
          );
            app.MapControllerRoute(
                name: "default",
                pattern:"{Controller=Home}/{Action=Index}/{id?}");
            app.UseStaticFiles();
            app.Run();
        }
    }
}
