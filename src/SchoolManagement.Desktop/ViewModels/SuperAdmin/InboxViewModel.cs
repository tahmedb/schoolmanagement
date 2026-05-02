using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Messaging;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class InboxViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IAdminService _adminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Inbox> _messages = new();

    [ObservableProperty]
    private ObservableCollection<User> _users = new();

    [ObservableProperty]
    private User? _selectedReceiver;

    [ObservableProperty]
    private string _newSubject = string.Empty;

    [ObservableProperty]
    private string _newBody = string.Empty;

    [ObservableProperty]
    private string _viewMode = "Inbox";

    [ObservableProperty]
    private bool _isComposeVisible;

    public InboxViewModel(ISuperAdminService superAdminService, IDialogService dialogService, ISessionService sessionService)
    {
        _superAdminService = superAdminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _adminService = App.ServiceProvider.GetRequiredService<IAdminService>();
        _ = LoadInboxAsync();
        _ = LoadUsersAsync();
    }

    [RelayCommand]
    private async Task LoadInboxAsync()
    {
        ViewMode = "Inbox";
        IsComposeVisible = false;
        var userId = _sessionService.CurrentUser?.Id ?? 0;
        SetBusy(true, "Loading inbox...");
        try
        {
            var items = await _superAdminService.GetInboxAsync(userId);
            Messages = new ObservableCollection<Inbox>(items);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to load inbox: {ex.Message}");
        }
        finally
        {
            SetBusy(false);
        }
    }

    [RelayCommand]
    private async Task LoadSentAsync()
    {
        ViewMode = "Sent";
        IsComposeVisible = false;
        var userId = _sessionService.CurrentUser?.Id ?? 0;
        SetBusy(true, "Loading sent messages...");
        try
        {
            var items = await _superAdminService.GetSentMessagesAsync(userId);
            Messages = new ObservableCollection<Inbox>(items);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to load sent messages: {ex.Message}");
        }
        finally
        {
            SetBusy(false);
        }
    }

    [RelayCommand]
    private async Task LoadUsersAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId;
        if (schoolId.HasValue)
        {
            var users = await _adminService.GetUsersBySchoolAsync(schoolId.Value);
            Users = new ObservableCollection<User>(users);
        }
    }

    [RelayCommand]
    private void ShowCompose()
    {
        IsComposeVisible = true;
        NewSubject = string.Empty;
        NewBody = string.Empty;
        SelectedReceiver = null;
    }

    [RelayCommand]
    private void CancelCompose()
    {
        IsComposeVisible = false;
    }

    [RelayCommand]
    private async Task SendMessageAsync()
    {
        if (SelectedReceiver == null)
        {
            _dialogService.ShowWarning("Please select a receiver.");
            return;
        }
        if (string.IsNullOrWhiteSpace(NewSubject))
        {
            _dialogService.ShowWarning("Subject is required.");
            return;
        }
        if (string.IsNullOrWhiteSpace(NewBody))
        {
            _dialogService.ShowWarning("Message body is required.");
            return;
        }

        SetBusy(true, "Sending message...");
        try
        {
            var msg = new Inbox
            {
                SenderId = _sessionService.CurrentUser?.Id ?? 0,
                ReceiverId = SelectedReceiver.Id,
                Subject = NewSubject,
                Body = NewBody
            };

            await _superAdminService.SendMessageAsync(msg);
            _dialogService.ShowInfo("Message sent successfully.");
            IsComposeVisible = false;
            await LoadSentAsync();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to send message: {ex.Message}");
        }
        finally
        {
            SetBusy(false);
        }
    }

    [RelayCommand]
    private async Task MarkAsReadAsync(Inbox message)
    {
        if (!message.IsRead)
        {
            try
            {
                await _superAdminService.MarkMessageAsReadAsync(message.Id);
                await LoadInboxAsync();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Failed to mark as read: {ex.Message}");
            }
        }
    }

    [RelayCommand]
    private async Task DeleteMessageAsync(Inbox message)
    {
        if (_dialogService.ShowConfirm($"Delete message '{message.Subject}'?"))
        {
            try
            {
                await _superAdminService.DeleteMessageAsync(message.Id);
                Messages.Remove(message);
                _dialogService.ShowInfo("Message deleted.");
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Failed to delete message: {ex.Message}");
            }
        }
    }
}
