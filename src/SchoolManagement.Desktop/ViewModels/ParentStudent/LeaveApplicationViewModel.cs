using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.ParentStudent;

public partial class LeaveApplicationViewModel : BaseViewModel
{
    private readonly IParentStudentService _parentStudentService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<LeaveApplication> _leaves = new();
    [ObservableProperty] private string _reason = string.Empty;
    [ObservableProperty] private DateTime _fromDate = DateTime.Today;
    [ObservableProperty] private DateTime _toDate = DateTime.Today.AddDays(1);

    public LeaveApplicationViewModel(IParentStudentService parentStudentService, ISessionService sessionService, IDialogService dialogService)
    {
        _parentStudentService = parentStudentService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadLeavesAsync();
    }

    [RelayCommand]
    private async Task LoadLeavesAsync()
    {
        var userId = _sessionService.CurrentUser?.Id ?? 0;
        var items = await _parentStudentService.GetLeaveApplicationsAsync(userId);
        Leaves = new ObservableCollection<LeaveApplication>(items);
    }

    [RelayCommand]
    private async Task SubmitLeaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Reason))
        {
            _dialogService.ShowWarning("Reason is required.");
            return;
        }
        var leave = new LeaveApplication
        {
            UserId = _sessionService.CurrentUser?.Id ?? 0,
            Reason = Reason,
            FromDate = FromDate,
            ToDate = ToDate
        };
        await _parentStudentService.CreateLeaveApplicationAsync(leave);
        await LoadLeavesAsync();
        Reason = string.Empty;
        _dialogService.ShowInfo("Leave application submitted.");
    }
}
