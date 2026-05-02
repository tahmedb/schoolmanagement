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
    private DailyExpense? _selectedExpense;

    [ObservableProperty]
    private bool _isEditingExpense;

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

    public string SaveExpenseActionText => IsEditingExpense ? "Update Expense" : "+ Add Expense";

    partial void OnIsEditingExpenseChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveExpenseActionText));
    }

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
    private void StartEditExpense(DailyExpense? expense)
    {
        if (expense == null)
            return;

        SelectedExpense = expense;
        NewCategory = expense.ExpenseCategory;
        NewDescription = expense.Description;
        NewAmount = expense.Amount;
        NewExpenseDate = expense.ExpenseDate;
        IsEditingExpense = true;
    }

    [RelayCommand]
    private void CancelEditExpense()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveExpenseAsync()
    {
        if (!ValidateRequired(NewCategory, "Category", _dialogService)
            || !ValidateRequired(NewDescription, "Description", _dialogService))
        {
            return;
        }

        if (NewAmount <= 0)
        {
            _dialogService.ShowWarning("Amount must be greater than zero.");
            return;
        }

        if (IsEditingExpense && SelectedExpense != null)
        {
            SelectedExpense.ExpenseCategory = NewCategory;
            SelectedExpense.Description = NewDescription;
            SelectedExpense.Amount = NewAmount;
            SelectedExpense.ExpenseDate = NewExpenseDate;

            await _accountsService.UpdateDailyExpenseAsync(SelectedExpense);
            _dialogService.ShowInfo("Expense updated.");
        }
        else
        {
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
            _dialogService.ShowInfo("Expense added.");
        }

        await LoadExpensesAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteExpenseAsync(DailyExpense expense)
    {
        if (_dialogService.ShowConfirm($"Delete expense '{expense.Description}'?"))
        {
            await _accountsService.DeleteDailyExpenseAsync(expense.Id);
            await LoadExpensesAsync();

            if (SelectedExpense?.Id == expense.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedExpense = null;
        IsEditingExpense = false;
        NewCategory = string.Empty;
        NewDescription = string.Empty;
        NewAmount = 0;
        NewExpenseDate = DateTime.Today;
    }
}
