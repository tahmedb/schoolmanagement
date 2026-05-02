using CommunityToolkit.Mvvm.ComponentModel;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Dashboard;

public partial class DashboardViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IAdminService _adminService;
    private readonly IPrincipalService _principalService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private int _stat1;
    [ObservableProperty] private int _stat2;
    [ObservableProperty] private int _stat3;
    [ObservableProperty] private int _stat4;
    [ObservableProperty] private string _stat1Label = string.Empty;
    [ObservableProperty] private string _stat2Label = string.Empty;
    [ObservableProperty] private string _stat3Label = string.Empty;
    [ObservableProperty] private string _stat4Label = string.Empty;
    [ObservableProperty] private string _welcomeMessage = string.Empty;

    public DashboardViewModel(ISuperAdminService superAdminService, IAdminService adminService,
                               IPrincipalService principalService, ISessionService sessionService)
    {
        _superAdminService = superAdminService;
        _adminService = adminService;
        _principalService = principalService;
        _sessionService = sessionService;

        var user = _sessionService.CurrentUser;
        var role = _sessionService.CurrentRole;
        WelcomeMessage = $"Welcome, {user?.FullName ?? "User"}! Role: {role}";
        _ = LoadStatsAsync();
    }

    private async Task LoadStatsAsync()
    {
        try
        {
            var role = _sessionService.CurrentRole;
            var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;

            switch (role)
            {
                case Role.SuperAdmin:
                    Stat1Label = "Total Schools";
                    Stat2Label = "Pending Requests";
                    Stat3Label = "Active Users";
                    Stat4Label = "Total Quotas";

                    var schools = await _superAdminService.GetAllSchoolsAsync();
                    Stat1 = schools.Count();
                    var requests = await _superAdminService.GetPendingRequestsAsync();
                    Stat2 = requests.Count();
                    var quotas = await _superAdminService.GetAllQuotasAsync();
                    Stat4 = quotas.Count();
                    break;

                case Role.Admin:
                    Stat1Label = "Total Users";
                    Stat2Label = "Total Students";
                    Stat3Label = "Total Teachers";
                    Stat4Label = "Total Classes";

                    var users = await _adminService.GetUsersBySchoolAsync(schoolId);
                    Stat1 = users.Count();
                    var students = await _adminService.GetStudentsBySchoolAsync(schoolId);
                    Stat2 = students.Count();
                    var teachers = await _adminService.GetTeachersBySchoolAsync(schoolId);
                    Stat3 = teachers.Count();
                    var classes = await _adminService.GetClassesAsync(schoolId);
                    Stat4 = classes.Count();
                    break;

                case Role.Principal:
                    Stat1Label = "Total Students";
                    Stat2Label = "Total Teachers";
                    Stat3Label = "Pending Leaves";
                    Stat4Label = "Total Notices";

                    var pStudents = await _adminService.GetStudentsBySchoolAsync(schoolId);
                    Stat1 = pStudents.Count();
                    var pTeachers = await _adminService.GetTeachersBySchoolAsync(schoolId);
                    Stat2 = pTeachers.Count();
                    var leaves = await _principalService.GetPendingLeaveApplicationsAsync(schoolId);
                    Stat3 = leaves.Count();
                    var notices = await _principalService.GetNoticesAsync(schoolId);
                    Stat4 = notices.Count();
                    break;

                default:
                    Stat1Label = "Quick Stats";
                    Stat2Label = "Upcoming";
                    Stat3Label = "Pending";
                    Stat4Label = "Completed";
                    break;
            }
        }
        catch { }
    }
}
