using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class FeesViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Fee> _fees = new();

    [ObservableProperty]
    private int _filterStudentId;

    public FeesViewModel(IPrincipalService principalService, IDialogService dialogService, ISessionService sessionService)
    {
        _principalService = principalService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadFeesAsync();
    }

    partial void OnFilterStudentIdChanged(int value)
    {
        _ = LoadFeesAsync();
    }

    [RelayCommand]
    private async Task LoadFeesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        int? studentId = FilterStudentId > 0 ? FilterStudentId : null;

        SetBusy(true, "Loading fees...");
        var items = await _principalService.GetFeesAsync(schoolId, studentId);
        Fees = new ObservableCollection<Fee>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task MarkAsPaidAsync(Fee fee)
    {
        if (_dialogService.ShowConfirm($"Mark fee '{fee.FeeName}' as paid?"))
        {
            await _principalService.UpdateFeeStatusAsync(fee.Id, "Paid", null);
            _dialogService.ShowInfo("Fee marked as paid.");
            await LoadFeesAsync();
        }
    }
}
