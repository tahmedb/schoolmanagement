using CommunityToolkit.Mvvm.ComponentModel;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Dashboard;

public partial class DashboardViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private int _totalSchools;
    [ObservableProperty] private int _totalUsers;
    [ObservableProperty] private int _totalStudents;
    [ObservableProperty] private int _totalTeachers;
    [ObservableProperty] private int _pendingRequests;
    [ObservableProperty] private string _welcomeMessage = string.Empty;

    public DashboardViewModel(ISuperAdminService superAdminService, ISessionService sessionService)
    {
        _superAdminService = superAdminService;
        _sessionService = sessionService;

        var user = _sessionService.CurrentUser;
        WelcomeMessage = $"Welcome, {user?.FullName ?? "User"}! Role: {_sessionService.CurrentRole}";

        _ = LoadStatsAsync();
    }

    private async Task LoadStatsAsync()
    {
        try
        {
            var schools = await _superAdminService.GetAllSchoolsAsync();
            TotalSchools = schools.Count();

            var requests = await _superAdminService.GetPendingRequestsAsync();
            PendingRequests = requests.Count();
        }
        catch { }
    }
}
