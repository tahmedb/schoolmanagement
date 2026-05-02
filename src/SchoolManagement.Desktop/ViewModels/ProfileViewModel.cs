using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels;

public partial class ProfileViewModel : BaseViewModel
{
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;
    private readonly IAuthService _authService;

    [ObservableProperty] private string _fullName = string.Empty;
    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _phone = string.Empty;
    [ObservableProperty] private string _address = string.Empty;
    [ObservableProperty] private string _username = string.Empty;
    [ObservableProperty] private string _oldPassword = string.Empty;
    [ObservableProperty] private string _newPassword = string.Empty;
    [ObservableProperty] private string _confirmPassword = string.Empty;

    public ProfileViewModel(ISessionService sessionService, IDialogService dialogService, IAuthService authService)
    {
        _sessionService = sessionService;
        _dialogService = dialogService;
        _authService = authService;
        LoadProfile();
    }

    private void LoadProfile()
    {
        var user = _sessionService.CurrentUser;
        if (user == null) return;
        FullName = user.FullName;
        Email = user.Email;
        Phone = user.Phone ?? string.Empty;
        Address = user.Address ?? string.Empty;
        Username = user.Username;
    }

    [RelayCommand]
    private async Task UpdateProfileAsync()
    {
        var user = _sessionService.CurrentUser;
        if (user == null) return;
        user.FullName = FullName;
        user.Email = Email;
        user.Phone = Phone;
        user.Address = Address;
        await _authService.UpdateUserAsync(user);
        _dialogService.ShowInfo("Profile updated successfully.");
    }

    [RelayCommand]
    private async Task ChangePasswordAsync()
    {
        if (string.IsNullOrWhiteSpace(OldPassword) || string.IsNullOrWhiteSpace(NewPassword))
        {
            _dialogService.ShowWarning("Old and new passwords are required.");
            return;
        }
        if (NewPassword != ConfirmPassword)
        {
            _dialogService.ShowWarning("New passwords do not match.");
            return;
        }
        var user = _sessionService.CurrentUser;
        if (user == null) return;
        var result = await _authService.ChangePasswordAsync(user.Id, OldPassword, NewPassword);
        if (result)
        {
            _dialogService.ShowInfo("Password changed successfully.");
            OldPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
        }
        else
        {
            _dialogService.ShowWarning("Old password is incorrect.");
        }
    }
}
