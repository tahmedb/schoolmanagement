using CommunityToolkit.Mvvm.ComponentModel;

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
}
