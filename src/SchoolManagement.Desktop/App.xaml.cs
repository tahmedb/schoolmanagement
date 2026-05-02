using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Desktop.ViewModels;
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
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IPrincipalService, PrincipalService>();
        services.AddScoped<ITeacherService, TeacherService>();
        services.AddScoped<IParentStudentService, ParentStudentService>();
        services.AddScoped<IAccountsService, AccountsService>();

        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainViewModel>();

        services.AddTransient<LoginView>();
        services.AddTransient<LoginWindow>();
        services.AddTransient<MainWindow>();

        services.AddTransient<DashboardViewModel>();
        services.AddTransient<DashboardView>();

        services.AddTransient<SiteMenusViewModel>();
        services.AddTransient<SiteMenusView>();
        services.AddTransient<SiteLinksViewModel>();
        services.AddTransient<SiteLinksView>();
        services.AddTransient<PagesViewModel>();
        services.AddTransient<PagesView>();
        services.AddTransient<SchoolsViewModel>();
        services.AddTransient<SchoolsView>();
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

        services.AddTransient<Views.Principal.AttendanceView>();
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

        services.AddTransient<ViewModels.SuperAdmin.SiteAdminsViewModel>();
        services.AddTransient<ViewModels.SuperAdmin.CollegeRequestsViewModel>();
        services.AddTransient<ViewModels.SuperAdmin.SiteUsageViewModel>();
        services.AddTransient<ViewModels.SuperAdmin.RecordManagementViewModel>();
        services.AddTransient<ViewModels.SuperAdmin.QuotaViewModel>();
        services.AddTransient<ViewModels.SuperAdmin.InboxViewModel>();
        services.AddTransient<ViewModels.SuperAdmin.AlertsViewModel>();
        services.AddTransient<ViewModels.SuperAdmin.FeedbackViewModel>();
        services.AddTransient<ViewModels.Admin.UsersViewModel>();
        services.AddTransient<ViewModels.Admin.ClassesViewModel>();
        services.AddTransient<ViewModels.Admin.SubjectsViewModel>();
        services.AddTransient<ViewModels.Admin.EventsViewModel>();
        services.AddTransient<ViewModels.Admin.NewsViewModel>();
        services.AddTransient<ViewModels.Principal.AttendanceViewModel>();
        services.AddTransient<ViewModels.Principal.TimeTableViewModel>();
        services.AddTransient<ViewModels.Principal.NoticesViewModel>();
        services.AddTransient<ViewModels.Principal.LeaveApplicationsViewModel>();
        services.AddTransient<ViewModels.Principal.FeesViewModel>();
        services.AddTransient<ViewModels.Teacher.MarksViewModel>();
        services.AddTransient<ViewModels.Teacher.AssignmentsViewModel>();
        services.AddTransient<ViewModels.Teacher.HomeworkViewModel>();
        services.AddTransient<ViewModels.Teacher.StudyMaterialViewModel>();
        services.AddTransient<ViewModels.ParentStudent.ExamDetailsViewModel>();
        services.AddTransient<ViewModels.ParentStudent.ReportCardViewModel>();
        services.AddTransient<ViewModels.ParentStudent.BusDetailsViewModel>();
        services.AddTransient<ViewModels.Accounts.DailyExpensesViewModel>();
        services.AddTransient<ViewModels.Accounts.MonthlyReportsViewModel>();
        services.AddTransient<ViewModels.Accounts.SalariesViewModel>();
        services.AddTransient<ViewModels.Accounts.StudentFeesViewModel>();

        services.AddTransient<ProfileViewModel>();
        services.AddTransient<ProfileView>();

        services.AddTransient<ViewModels.Admin.AboutCollegeViewModel>();
        services.AddTransient<Views.Admin.AboutCollegeView>();
        services.AddTransient<ViewModels.Admin.ConfigurationViewModel>();
        services.AddTransient<Views.Admin.ConfigurationView>();
        services.AddTransient<ViewModels.Admin.UserLogsViewModel>();
        services.AddTransient<Views.Admin.UserLogsView>();
        services.AddTransient<ViewModels.Admin.BusSchedulesViewModel>();
        services.AddTransient<Views.Admin.BusSchedulesView>();
        services.AddTransient<ViewModels.Admin.HolidaysViewModel>();
        services.AddTransient<Views.Admin.HolidaysView>();
        services.AddTransient<ViewModels.Admin.PromotionsViewModel>();
        services.AddTransient<Views.Admin.PromotionsView>();

        services.AddTransient<ViewModels.Principal.BusDetailManageViewModel>();
        services.AddTransient<Views.Principal.BusDetailManageView>();
        services.AddTransient<ViewModels.Principal.BusScheduleManageViewModel>();
        services.AddTransient<Views.Principal.BusScheduleManageView>();
        services.AddTransient<ViewModels.Principal.BirthdayGreetingViewModel>();
        services.AddTransient<Views.Principal.BirthdayGreetingView>();
        services.AddTransient<ViewModels.Principal.ReminderViewModel>();
        services.AddTransient<Views.Principal.ReminderView>();
        services.AddTransient<ViewModels.Principal.StudentDetailViewModel>();
        services.AddTransient<Views.Principal.StudentDetailView>();
        services.AddTransient<ViewModels.Principal.TeacherDetailViewModel>();
        services.AddTransient<Views.Principal.TeacherDetailView>();
        services.AddTransient<ViewModels.Principal.StaffDetailViewModel>();
        services.AddTransient<Views.Principal.StaffDetailView>();
        services.AddTransient<ViewModels.Principal.StudentAcademicReportViewModel>();
        services.AddTransient<Views.Principal.StudentAcademicReportView>();

        services.AddTransient<ViewModels.Teacher.TeacherAttendanceViewModel>();
        services.AddTransient<Views.Teacher.TeacherAttendanceView>();
        services.AddTransient<ViewModels.Teacher.TeacherTimeTableViewModel>();
        services.AddTransient<Views.Teacher.TeacherTimeTableView>();
        services.AddTransient<ViewModels.Teacher.TutorialNotesViewModel>();
        services.AddTransient<Views.Teacher.TutorialNotesView>();
        services.AddTransient<ViewModels.Teacher.BooksViewModel>();
        services.AddTransient<Views.Teacher.BooksView>();
        services.AddTransient<ViewModels.Teacher.LibraryViewModel>();
        services.AddTransient<Views.Teacher.LibraryView>();
        services.AddTransient<ViewModels.Teacher.QuestionsViewModel>();
        services.AddTransient<Views.Teacher.QuestionsView>();
        services.AddTransient<ViewModels.Teacher.SchoolDressKitViewModel>();
        services.AddTransient<Views.Teacher.SchoolDressKitView>();
        services.AddTransient<ViewModels.Teacher.FeesDetailViewModel>();
        services.AddTransient<Views.Teacher.FeesDetailView>();
        services.AddTransient<ViewModels.Teacher.EventsReadViewModel>();
        services.AddTransient<Views.Teacher.EventsReadView>();
        services.AddTransient<ViewModels.Teacher.ExamScheduleReadViewModel>();
        services.AddTransient<Views.Teacher.ExamScheduleReadView>();
        services.AddTransient<ViewModels.Teacher.StudentReportsViewModel>();
        services.AddTransient<Views.Teacher.StudentReportsView>();

        services.AddTransient<ViewModels.ParentStudent.AttendanceViewModel>();
        services.AddTransient<Views.ParentStudent.AttendanceView>();
        services.AddTransient<ViewModels.ParentStudent.ViewAssignmentsViewModel>();
        services.AddTransient<Views.ParentStudent.ViewAssignmentsView>();
        services.AddTransient<ViewModels.ParentStudent.ViewHomeworkViewModel>();
        services.AddTransient<Views.ParentStudent.ViewHomeworkView>();
        services.AddTransient<ViewModels.ParentStudent.BusScheduleViewModel>();
        services.AddTransient<Views.ParentStudent.BusScheduleView>();
        services.AddTransient<ViewModels.ParentStudent.FeesStructureViewModel>();
        services.AddTransient<Views.ParentStudent.FeesStructureView>();

        services.AddTransient<ViewModels.ParentStudent.ViewEventsViewModel>();
        services.AddTransient<Views.ParentStudent.ViewEventsView>();
        services.AddTransient<ViewModels.ParentStudent.ViewNoticesViewModel>();
        services.AddTransient<Views.ParentStudent.ViewNoticesView>();
        services.AddTransient<ViewModels.ParentStudent.TeacherDetailViewModel>();
        services.AddTransient<Views.ParentStudent.TeacherDetailView>();
        services.AddTransient<ViewModels.ParentStudent.LeaveApplicationViewModel>();
        services.AddTransient<Views.ParentStudent.LeaveApplicationView>();
        services.AddTransient<ViewModels.ParentStudent.TimeTableReadViewModel>();
        services.AddTransient<Views.ParentStudent.TimeTableReadView>();
        services.AddTransient<ViewModels.ParentStudent.LibraryDetailViewModel>();
        services.AddTransient<Views.ParentStudent.LibraryDetailView>();
        services.AddTransient<ViewModels.ParentStudent.ReminderViewModel>();
        services.AddTransient<Views.ParentStudent.ReminderView>();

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
