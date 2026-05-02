namespace SchoolManagement.Desktop.Services;

public interface IDialogService
{
    void ShowInfo(string message);
    void ShowWarning(string message);
    void ShowError(string message);
    bool ShowConfirm(string message);
}
