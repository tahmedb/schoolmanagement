using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Messaging;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class AlertsViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Alert> _alerts = new();

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newMessage = string.Empty;

    [ObservableProperty]
    private AlertType _newAlertType = AlertType.Info;

    [ObservableProperty]
    private string _newTargetRole = string.Empty;

    public AlertsViewModel(ISuperAdminService superAdminService, IDialogService dialogService, ISessionService sessionService)
    {
        _superAdminService = superAdminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadAlertsAsync();
    }

    [RelayCommand]
    private async Task LoadAlertsAsync()
    {
        SetBusy(true, "Loading alerts...");
        var items = await _superAdminService.GetAlertsAsync();
        Alerts = new ObservableCollection<Alert>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task CreateAlertAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle) || string.IsNullOrWhiteSpace(NewMessage))
        {
            _dialogService.ShowWarning("Title and message are required.");
            return;
        }

        var alert = new Alert
        {
            Title = NewTitle,
            Message = NewMessage,
            AlertType = NewAlertType,
            TargetRole = string.IsNullOrWhiteSpace(NewTargetRole) ? null : NewTargetRole,
            CreatedByUserId = _sessionService.CurrentUser?.Id ?? 0
        };

        await _superAdminService.CreateAlertAsync(alert);
        _dialogService.ShowInfo("Alert created.");
        NewTitle = string.Empty;
        NewMessage = string.Empty;
        NewTargetRole = string.Empty;
        await LoadAlertsAsync();
    }

    [RelayCommand]
    private async Task DismissAlertAsync(Alert alert)
    {
        if (_dialogService.ShowConfirm($"Dismiss alert '{alert.Title}'?"))
        {
            await _superAdminService.DismissAlertAsync(alert.Id);
            _ = LoadAlertsAsync();
        }
    }
}
