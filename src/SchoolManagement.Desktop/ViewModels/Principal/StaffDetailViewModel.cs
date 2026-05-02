using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class StaffDetailViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private ObservableCollection<User> _staff = new();

    public StaffDetailViewModel(IPrincipalService principalService, ISessionService sessionService)
    {
        _principalService = principalService;
        _sessionService = sessionService;
        _ = LoadStaffAsync();
    }

    [RelayCommand]
    private async Task LoadStaffAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading staff...");
        var items = await _principalService.GetStaffDetailsAsync(schoolId);
        Staff = new ObservableCollection<User>(items);
        SetBusy(false);
    }
}
