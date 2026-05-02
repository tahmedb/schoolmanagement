using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class LeaveApplicationsViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<LeaveApplication> _leaveApplications = new();

    [ObservableProperty]
    private bool _showPendingOnly = true;

    public LeaveApplicationsViewModel(IPrincipalService principalService, IDialogService dialogService, ISessionService sessionService)
    {
        _principalService = principalService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadLeavesAsync();
    }

    [RelayCommand]
    private async Task LoadLeavesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading leave applications...");
        IEnumerable<LeaveApplication> items;
        if (ShowPendingOnly)
            items = await _principalService.GetPendingLeaveApplicationsAsync(schoolId);
        else
            items = await _principalService.GetLeaveApplicationsAsync(schoolId);
        LeaveApplications = new ObservableCollection<LeaveApplication>(items);
        SetBusy(false);
    }

    partial void OnShowPendingOnlyChanged(bool value) => _ = LoadLeavesAsync();

    [RelayCommand]
    private async Task ApproveLeaveAsync(LeaveApplication leave)
    {
        if (_dialogService.ShowConfirm("Approve this leave application?"))
        {
            var userId = _sessionService.CurrentUser?.Id ?? 0;
            await _principalService.ApproveLeaveAsync(leave.Id, userId);
            _dialogService.ShowInfo("Leave approved.");
            await LoadLeavesAsync();
        }
    }

    [RelayCommand]
    private async Task RejectLeaveAsync(LeaveApplication leave)
    {
        if (_dialogService.ShowConfirm("Reject this leave application?"))
        {
            var userId = _sessionService.CurrentUser?.Id ?? 0;
            await _principalService.RejectLeaveAsync(leave.Id, userId, "Declined by principal.");
            await LoadLeavesAsync();
        }
    }
}
