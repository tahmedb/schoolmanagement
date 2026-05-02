using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Admin;

public partial class ConfigurationViewModel : BaseViewModel
{
    private readonly IAdminService _adminService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<Configuration> _configurations = new();
    [ObservableProperty] private string _newKey = string.Empty;
    [ObservableProperty] private string _newValue = string.Empty;
    [ObservableProperty] private string _newDescription = string.Empty;

    public ConfigurationViewModel(IAdminService adminService, ISessionService sessionService, IDialogService dialogService)
    {
        _adminService = adminService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadConfigurationsAsync();
    }

    [RelayCommand]
    private async Task LoadConfigurationsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _adminService.GetConfigurationsAsync(schoolId);
        Configurations = new ObservableCollection<Configuration>(items);
    }

    [RelayCommand]
    private async Task AddConfigurationAsync()
    {
        if (string.IsNullOrWhiteSpace(NewKey) || string.IsNullOrWhiteSpace(NewValue))
        {
            _dialogService.ShowWarning("Key and Value are required.");
            return;
        }
        var config = new Configuration
        {
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            ConfigKey = NewKey,
            ConfigValue = NewValue,
            Description = NewDescription
        };
        await _adminService.CreateConfigurationAsync(config);
        await LoadConfigurationsAsync();
        NewKey = string.Empty;
        NewValue = string.Empty;
        NewDescription = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteConfigurationAsync(Configuration config)
    {
        if (_dialogService.ShowConfirm($"Delete configuration '{config.ConfigKey}'?"))
        {
            await _adminService.DeleteConfigurationAsync(config.Id);
            await LoadConfigurationsAsync();
        }
    }
}
