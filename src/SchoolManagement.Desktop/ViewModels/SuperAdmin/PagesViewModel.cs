using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class PagesViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private Page _welcomePage = new();

    [ObservableProperty]
    private Page _loggerHomePage = new();

    public PagesViewModel(ISuperAdminService superAdminService, IDialogService dialogService)
    {
        _superAdminService = superAdminService;
        _dialogService = dialogService;
        _ = LoadPagesAsync();
    }

    [RelayCommand]
    private async Task LoadPagesAsync()
    {
        SetBusy(true);
        WelcomePage = await _superAdminService.GetWelcomePageAsync();
        LoggerHomePage = await _superAdminService.GetLoggerHomePageAsync();
        SetBusy(false);
    }

    [RelayCommand]
    private async Task SaveWelcomePageAsync()
    {
        WelcomePage.PageType = Domain.Enums.PageType.WelcomePage;
        await _superAdminService.CreateOrUpdatePageAsync(WelcomePage);
        _dialogService.ShowInfo("Welcome page saved.");
    }

    [RelayCommand]
    private async Task SaveLoggerHomePageAsync()
    {
        LoggerHomePage.PageType = Domain.Enums.PageType.LoggerHomePage;
        await _superAdminService.CreateOrUpdatePageAsync(LoggerHomePage);
        _dialogService.ShowInfo("Logger home page saved.");
    }
}
