using Microsoft.EntityFrameworkCore;
using _6_аптп.Data;
using _6_аптп.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<SchoolContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("SchoolContext")));
var app = builder.Build();
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Home/Error");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Students}/{action=Index}/{id?}");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SchoolContext>();
    db.Database.EnsureCreated();
    if (!db.Students.Any())
    {
        db.Students.AddRange(new[] {
            new Student { FirstName="Amina", LastName="Sadykova", Specialty="Computer Science", Email="amina@example.com" },
            new Student { FirstName="Dias", LastName="Nurgali", Specialty="Information Systems", Email="dias@example.com" },
            new Student { FirstName="Aruzhan", LastName="Bekova", Specialty="Data Science", Email="aruzhan@example.com" },
            new Student { FirstName="Timur", LastName="Omarov", Specialty="Computer Science", Email="timur@example.com" },
            new Student { FirstName="Madina", LastName="Alimova", Specialty="Design", Email="madina@example.com" },
            new Student { FirstName="Ali", LastName="Karimov", Specialty="Information Systems", Email="ali@example.com" }
        });
        db.SaveChanges();
    }
}
app.Run();
