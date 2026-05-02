using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using SchoolManagement.Desktop.Services;

namespace SchoolManagement.Desktop.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    protected void SetBusy(bool busy, string? message = null)
    {
        IsBusy = busy;
        if (message != null)
            StatusMessage = message;
    }

    protected bool ValidateRequired(string? value, string fieldName, IDialogService dialogService)
    {
        if (!string.IsNullOrWhiteSpace(value))
            return true;

        dialogService.ShowWarning($"{fieldName} is required.");
        return false;
    }

    protected bool ValidatePositive(int value, string fieldName, IDialogService dialogService)
    {
        if (value > 0)
            return true;

        dialogService.ShowWarning($"{fieldName} must be greater than zero.");
        return false;
    }

    protected bool ValidatePhone(string? phone, string fieldName, IDialogService dialogService, bool allowEmpty = true)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return allowEmpty;

        if (Regex.IsMatch(phone, "^[0-9+()\\-\\s]{7,20}$"))
            return true;

        dialogService.ShowWarning($"{fieldName} is not valid.");
        return false;
    }

    protected bool TryParseTime(string timeText, string fieldName, IDialogService dialogService, out TimeSpan time)
    {
        if (TimeSpan.TryParse(timeText, out time))
            return true;

        dialogService.ShowWarning($"{fieldName} must be a valid time (e.g. 08:00).");
        return false;
    }
}
