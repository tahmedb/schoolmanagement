using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Accounts;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Accounts;

public partial class StudentFeesViewModel : BaseViewModel
{
    private readonly IAccountsService _accountsService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<StudentFee> _studentFees = new();

    [ObservableProperty]
    private decimal _paymentAmount;

    [ObservableProperty]
    private string _transactionId = string.Empty;

    public StudentFeesViewModel(IAccountsService accountsService, IDialogService dialogService, ISessionService sessionService)
    {
        _accountsService = accountsService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadFeesAsync();
    }

    [RelayCommand]
    private async Task LoadFeesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading fees...");
        var items = await _accountsService.GetStudentFeesAsync(schoolId);
        StudentFees = new ObservableCollection<StudentFee>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task RecordPaymentAsync(StudentFee fee)
    {
        if (PaymentAmount <= 0)
        {
            _dialogService.ShowWarning("Payment amount must be greater than zero.");
            return;
        }

        await _accountsService.RecordStudentFeePaymentAsync(fee.Id, PaymentAmount, TransactionId);
        _dialogService.ShowInfo("Payment recorded.");
        PaymentAmount = 0;
        TransactionId = string.Empty;
        await LoadFeesAsync();
    }
}
