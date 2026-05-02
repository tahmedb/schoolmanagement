using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Admin;

public partial class UserLogsViewModel : BaseViewModel
{
    private readonly IAdminService _adminService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private ObservableCollection<UserLog> _logs = new();

    public UserLogsViewModel(IAdminService adminService, ISessionService sessionService)
    {
        _adminService = adminService;
        _sessionService = sessionService;
        _ = LoadLogsAsync();
    }

    [RelayCommand]
    private async Task LoadLogsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading logs...");
        var items = await _adminService.GetUserLogsAsync(schoolId);
        Logs = new ObservableCollection<UserLog>(items);
        SetBusy(false);
    }
}
