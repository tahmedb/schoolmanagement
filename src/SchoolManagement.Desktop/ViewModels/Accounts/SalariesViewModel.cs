using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Accounts;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Accounts;

public partial class SalariesViewModel : BaseViewModel
{
    private readonly IAccountsService _accountsService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Salary> _salaries = new();

    [ObservableProperty]
    private int _employeeUserId;

    [ObservableProperty]
    private decimal _baseSalary;

    [ObservableProperty]
    private decimal _allowances;

    [ObservableProperty]
    private decimal _deductions;

    [ObservableProperty]
    private string _salaryMonth = DateTime.Today.ToString("yyyy-MM");

    public SalariesViewModel(IAccountsService accountsService, IDialogService dialogService, ISessionService sessionService)
    {
        _accountsService = accountsService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadSalariesAsync();
    }

    [RelayCommand]
    private async Task LoadSalariesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading salaries...");
        var items = await _accountsService.GetSalariesAsync(schoolId);
        Salaries = new ObservableCollection<Salary>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task AddSalaryAsync()
    {
        if (BaseSalary <= 0)
        {
            _dialogService.ShowWarning("Base salary must be greater than zero.");
            return;
        }

        var salary = new Salary
        {
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            EmployeeUserId = EmployeeUserId,
            BaseSalary = BaseSalary,
            Allowances = Allowances,
            Deductions = Deductions,
            NetSalary = BaseSalary + Allowances - Deductions,
            SalaryMonth = DateTime.ParseExact(SalaryMonth, "yyyy-MM", null)
        };

        await _accountsService.CreateSalaryAsync(salary);
        _dialogService.ShowInfo("Salary record created.");
        await LoadSalariesAsync();
    }
}
