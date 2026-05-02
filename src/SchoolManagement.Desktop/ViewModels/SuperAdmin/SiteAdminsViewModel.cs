using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class SiteAdminsViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IAdminService _adminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<School> _schools = new();

    [ObservableProperty]
    private School? _selectedSchool;

    [ObservableProperty]
    private ObservableCollection<SiteAdmin> _siteAdmins = new();

    [ObservableProperty]
    private ObservableCollection<User> _availableUsers = new();

    [ObservableProperty]
    private User? _selectedUser;

    public SiteAdminsViewModel(ISuperAdminService superAdminService, IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
    {
        _superAdminService = superAdminService;
        _adminService = adminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadSchoolsAsync();
    }

    [RelayCommand]
    private async Task LoadSchoolsAsync()
    {
        SetBusy(true, "Loading schools...");
        var items = await _superAdminService.GetAllSchoolsAsync();
        Schools = new ObservableCollection<School>(items);
        SetBusy(false);
    }

    partial void OnSelectedSchoolChanged(School? value)
    {
        if (value != null)
            _ = LoadSiteAdminsAsync();
    }

    [RelayCommand]
    private async Task LoadSiteAdminsAsync()
    {
        if (SelectedSchool == null) return;
        SetBusy(true, "Loading site admins...");
        var items = await _superAdminService.GetSiteAdminsBySchoolAsync(SelectedSchool.Id);
        SiteAdmins = new ObservableCollection<SiteAdmin>(items);

        var users = await _adminService.GetUsersBySchoolAsync(SelectedSchool.Id);
        var assignedIds = items.Select(sa => sa.UserId).ToHashSet();
        AvailableUsers = new ObservableCollection<User>(users.Where(u => !assignedIds.Contains(u.Id)));
        SetBusy(false);
    }

    [RelayCommand]
    private async Task AssignSiteAdminAsync()
    {
        if (SelectedSchool == null || SelectedUser == null) return;

        var siteAdmin = new SiteAdmin
        {
            UserId = SelectedUser.Id,
            SchoolId = SelectedSchool.Id,
            IsActive = true
        };
        await _superAdminService.AssignSiteAdminAsync(siteAdmin);
        _dialogService.ShowInfo("Site admin assigned successfully.");
        await LoadSiteAdminsAsync();
        SelectedUser = null;
    }

    [RelayCommand]
    private async Task RemoveSiteAdminAsync(SiteAdmin siteAdmin)
    {
        if (_dialogService.ShowConfirm($"Remove site admin '{siteAdmin.User?.FullName}'?"))
        {
            await _superAdminService.RemoveSiteAdminAsync(siteAdmin.Id);
            await LoadSiteAdminsAsync();
        }
    }
}
