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
    [ObservableProperty] private Configuration? _selectedConfiguration;
    [ObservableProperty] private bool _isEditingConfiguration;
    [ObservableProperty] private string _newKey = string.Empty;
    [ObservableProperty] private string _newValue = string.Empty;
    [ObservableProperty] private string _newDescription = string.Empty;

    public string SaveConfigurationActionText => IsEditingConfiguration ? "Update" : "+ Add";

    partial void OnIsEditingConfigurationChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveConfigurationActionText));
    }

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
    private void StartEditConfiguration(Configuration? config)
    {
        if (config == null)
            return;

        SelectedConfiguration = config;
        NewKey = config.ConfigKey;
        NewValue = config.ConfigValue;
        NewDescription = config.Description ?? string.Empty;
        IsEditingConfiguration = true;
    }

    [RelayCommand]
    private void CancelEditConfiguration()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveConfigurationAsync()
    {
        if (!ValidateRequired(NewKey, "Key", _dialogService)
            || !ValidateRequired(NewValue, "Value", _dialogService))
        {
            return;
        }

        if (IsEditingConfiguration && SelectedConfiguration != null)
        {
            SelectedConfiguration.ConfigKey = NewKey;
            SelectedConfiguration.ConfigValue = NewValue;
            SelectedConfiguration.Description = NewDescription;

            await _adminService.UpdateConfigurationAsync(SelectedConfiguration);
            _dialogService.ShowInfo("Configuration updated.");
        }
        else
        {
            var config = new Configuration
            {
                SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
                ConfigKey = NewKey,
                ConfigValue = NewValue,
                Description = NewDescription
            };

            await _adminService.CreateConfigurationAsync(config);
            _dialogService.ShowInfo("Configuration added.");
        }

        await LoadConfigurationsAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteConfigurationAsync(Configuration config)
    {
        if (_dialogService.ShowConfirm($"Delete configuration '{config.ConfigKey}'?"))
        {
            await _adminService.DeleteConfigurationAsync(config.Id);
            await LoadConfigurationsAsync();

            if (SelectedConfiguration?.Id == config.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedConfiguration = null;
        IsEditingConfiguration = false;
        NewKey = string.Empty;
        NewValue = string.Empty;
        NewDescription = string.Empty;
    }
}
