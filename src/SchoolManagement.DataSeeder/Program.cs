using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagement.Domain.Data;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Services;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.DataSeeder;

class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite("Data Source=SchoolManagement.db"));

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISuperAdminService, SuperAdminService>();

        var provider = services.BuildServiceProvider();

        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();

            if (!await db.Users.AnyAsync())
            {
                var superAdmin = new User
                {
                    Username = "superadmin",
                    Email = "admin@schoolmanagement.com",
                    FullName = "System Super Admin",
                    Role = Role.SuperAdmin,
                    IsActive = true,
                    Gender = Gender.Male
                };
                await authService.CreateUserAsync(superAdmin, "Admin@123");

                var school = new School
                {
                    Name = "PCMA High School",
                    ContactEmail = "info@pcma.edu",
                    ContactPhone = "+1-555-0100",
                    Address = "123 Education Lane, Learning City",
                    Description = "PCMA HIGH SCHOOL: LEAD. CARE. INSPIRE.",
                    IsActive = true
                };

                db.Schools.Add(school);
                await db.SaveChangesAsync();

                var admin = new User
                {
                    Username = "admin",
                    Email = "admin@pcma.edu",
                    FullName = "School Admin",
                    Role = Role.Admin,
                    SchoolId = school.Id,
                    IsActive = true,
                    Gender = Gender.Male
                };
                await authService.CreateUserAsync(admin, "Admin@123");

                var pages = new List<Page>
                {
                    new() { Title = "Welcome", Content = "Welcome to PCMA High School Management System.", PageType = PageType.WelcomePage, IsActive = true },
                    new() { Title = "Logger Home", Content = "Logger dashboard overview.", PageType = PageType.LoggerHomePage, IsActive = true }
                };
                db.Pages.AddRange(pages);

                var quota = new Quota
                {
                    SchoolId = school.Id,
                    MaxUsers = 500,
                    MaxStorageGb = 100,
                    MaxAdmins = 5,
                    MaxTeachers = 50,
                    MaxStudents = 450,
                    DefinedByUserId = superAdmin.Id
                };
                db.Quotas.Add(quota);

                await db.SaveChangesAsync();

                Console.WriteLine("Seed data created successfully!");
                Console.WriteLine($"Super Admin: superadmin / Admin@123");
                Console.WriteLine($"Admin: admin / Admin@123");
            }
            else
            {
                Console.WriteLine("Database already contains data. Skipping seed.");
            }
        }
    }
}
