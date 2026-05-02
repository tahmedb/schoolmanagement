using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Accounts;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Accounts;

public partial class MonthlyReportsViewModel : BaseViewModel
{
    private readonly IAccountsService _accountsService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<MonthlyReport> _reports = new();

    [ObservableProperty]
    private int _selectedYear = DateTime.Today.Year;

    [ObservableProperty]
    private int _selectedMonth = DateTime.Today.Month;

    public MonthlyReportsViewModel(IAccountsService accountsService, IDialogService dialogService, ISessionService sessionService)
    {
        _accountsService = accountsService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadReportsAsync();
    }

    [RelayCommand]
    private async Task LoadReportsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading reports...");
        var items = await _accountsService.GetMonthlyReportsAsync(schoolId, SelectedYear);
        Reports = new ObservableCollection<MonthlyReport>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task GenerateReportAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var userId = _sessionService.CurrentUser?.Id ?? 0;

        if (_dialogService.ShowConfirm($"Generate report for {SelectedMonth}/{SelectedYear}?"))
        {
            await _accountsService.GenerateMonthlyReportAsync(schoolId, SelectedMonth, SelectedYear, userId);
            _dialogService.ShowInfo("Report generated.");
            await LoadReportsAsync();
        }
    }
}
