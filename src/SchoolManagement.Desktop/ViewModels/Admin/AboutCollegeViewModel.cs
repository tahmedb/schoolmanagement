using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Admin;

public partial class AboutCollegeViewModel : BaseViewModel
{
    private readonly IAdminService _adminService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private string _mission = string.Empty;
    [ObservableProperty] private string _vision = string.Empty;
    [ObservableProperty] private string _history = string.Empty;
    [ObservableProperty] private string _description = string.Empty;

    public AboutCollegeViewModel(IAdminService adminService, ISessionService sessionService, IDialogService dialogService)
    {
        _adminService = adminService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadAboutAsync();
    }

    [RelayCommand]
    private async Task LoadAboutAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading...");
        var about = await _adminService.GetAboutCollegeAsync(schoolId);
        if (about != null)
        {
            Mission = about.Mission ?? string.Empty;
            Vision = about.Vision ?? string.Empty;
            History = about.History ?? string.Empty;
            Description = about.Description ?? string.Empty;
        }
        SetBusy(false);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var about = new AboutCollege
        {
            SchoolId = schoolId,
            Mission = Mission,
            Vision = Vision,
            History = History,
            Description = Description
        };
        await _adminService.SaveAboutCollegeAsync(about);
        _dialogService.ShowInfo("About College saved successfully.");
    }
}
