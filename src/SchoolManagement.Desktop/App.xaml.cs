using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Desktop.ViewModels;
using SchoolManagement.Desktop.Views;
using SchoolManagement.Desktop.Views.Admin;
using SchoolManagement.Desktop.Views.ParentStudent;
using SchoolManagement.Desktop.Views.Principal;
using SchoolManagement.Desktop.Views.SuperAdmin;
using SchoolManagement.Desktop.Views.Teacher;
using SchoolManagement.Domain.Data;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Services;
using SchoolManagement.Domain.Services.Interfaces;
using SchoolManagement.Desktop.ViewModels.Dashboard;
using SchoolManagement.Desktop.ViewModels.SuperAdmin;

namespace SchoolManagement.Desktop;

public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        var dbPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SchoolManagement.db");

        var builder = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        var configuration = builder.Build();

        var services = new ServiceCollection();

        services.AddSingleton<IConfiguration>(configuration);

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"), ServiceLifetime.Scoped, ServiceLifetime.Scoped);

        services.AddSingleton<ISessionService, SessionService>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IDialogService, DialogService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISuperAdminService, SuperAdminService>();

        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainViewModel>();

        services.AddTransient<LoginView>();
        services.AddTransient<LoginWindow>();
        services.AddTransient<MainWindow>();

        services.AddTransient<DashboardViewModel>();
        services.AddTransient<DashboardView>();

        services.AddTransient<SiteMenusViewModel>();
        services.AddTransient<SiteMenusView>();
        services.AddTransient<SiteLinksView>();
        services.AddTransient<SiteLinksViewModel>();
        services.AddTransient<PagesView>();
        services.AddTransient<PagesViewModel>();
        services.AddTransient<SchoolsView>();
        services.AddTransient<SchoolsViewModel>();
        services.AddTransient<SiteAdminsView>();
        services.AddTransient<CollegeRequestsView>();
        services.AddTransient<SiteUsageView>();
        services.AddTransient<RecordManagementView>();
        services.AddTransient<QuotaView>();
        services.AddTransient<InboxView>();
        services.AddTransient<AlertsView>();
        services.AddTransient<FeedbackView>();

        services.AddTransient<UsersView>();
        services.AddTransient<ClassesView>();
        services.AddTransient<SubjectsView>();
        services.AddTransient<EventsView>();
        services.AddTransient<NewsView>();

        services.AddTransient<AttendanceView>();
        services.AddTransient<TimeTableView>();
        services.AddTransient<NoticesView>();
        services.AddTransient<LeaveApplicationsView>();
        services.AddTransient<FeesView>();

        services.AddTransient<MarksView>();
        services.AddTransient<AssignmentsView>();
        services.AddTransient<HomeworkView>();
        services.AddTransient<StudyMaterialView>();

        services.AddTransient<ExamDetailsView>();
        services.AddTransient<ReportCardView>();
        services.AddTransient<BusDetailsView>();

        ServiceProvider = services.BuildServiceProvider();

        using (var scope = ServiceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            if (!db.Users.Any())
            {
                var auth = scope.ServiceProvider.GetRequiredService<IAuthService>();
                var superAdmin = new User
                {
                    Username = "superadmin",
                    Email = "admin@schoolmanagement.com",
                    FullName = "System Super Admin",
                    Role = Role.SuperAdmin,
                    IsActive = true,
                    Gender = Gender.Male
                };
                auth.CreateUserAsync(superAdmin, "Admin@123").GetAwaiter().GetResult();

                var school = new SchoolManagement.Domain.Entities.SuperAdmin.School
                {
                    Name = "PCMA High School",
                    ContactEmail = "info@pcma.edu",
                    ContactPhone = "+1-555-0100",
                    Address = "123 Education Lane, Learning City",
                    Description = "PCMA HIGH SCHOOL: LEAD. CARE. INSPIRE.",
                    IsActive = true
                };
                db.Schools.Add(school);
                db.SaveChanges();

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
                auth.CreateUserAsync(admin, "Admin@123").GetAwaiter().GetResult();
            }
        }

        var loginWindow = ServiceProvider.GetRequiredService<LoginWindow>();
        loginWindow.Show();
    }
}
