using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Accounts;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Accounts;

public partial class DailyExpensesViewModel : BaseViewModel
{
    private readonly IAccountsService _accountsService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<DailyExpense> _expenses = new();

    [ObservableProperty]
    private string _newCategory = string.Empty;

    [ObservableProperty]
    private string _newDescription = string.Empty;

    [ObservableProperty]
    private decimal _newAmount;

    [ObservableProperty]
    private DateTime _newExpenseDate = DateTime.Today;

    [ObservableProperty]
    private DateTime _filterFrom = DateTime.Today.AddMonths(-1);

    [ObservableProperty]
    private DateTime _filterTo = DateTime.Today;

    [ObservableProperty]
    private decimal _totalAmount;

    public DailyExpensesViewModel(IAccountsService accountsService, IDialogService dialogService, ISessionService sessionService)
    {
        _accountsService = accountsService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadExpensesAsync();
    }

    [RelayCommand]
    private async Task LoadExpensesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading expenses...");
        var items = await _accountsService.GetDailyExpensesAsync(schoolId, FilterFrom, FilterTo);
        Expenses = new ObservableCollection<DailyExpense>(items);
        TotalAmount = items.Sum(e => e.Amount);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task AddExpenseAsync()
    {
        if (string.IsNullOrWhiteSpace(NewCategory) || string.IsNullOrWhiteSpace(NewDescription) || NewAmount <= 0)
        {
            _dialogService.ShowWarning("Category, description, and amount are required.");
            return;
        }

        var expense = new DailyExpense
        {
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            ExpenseCategory = NewCategory,
            Description = NewDescription,
            Amount = NewAmount,
            ExpenseDate = NewExpenseDate,
            EnteredByUserId = _sessionService.CurrentUser?.Id ?? 0
        };

        await _accountsService.CreateDailyExpenseAsync(expense);
        await LoadExpensesAsync();
        NewCategory = string.Empty;
        NewDescription = string.Empty;
        NewAmount = 0;
    }

    [RelayCommand]
    private async Task DeleteExpenseAsync(DailyExpense expense)
    {
        if (_dialogService.ShowConfirm($"Delete expense '{expense.Description}'?"))
        {
            await _accountsService.DeleteDailyExpenseAsync(expense.Id);
            await LoadExpensesAsync();
        }
    }
}
