using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Messaging;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class InboxViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Inbox> _messages = new();

    [ObservableProperty]
    private string _newSubject = string.Empty;

    [ObservableProperty]
    private string _newBody = string.Empty;

    [ObservableProperty]
    private int _receiverId;

    [ObservableProperty]
    private string _viewMode = "Inbox";

    public InboxViewModel(ISuperAdminService superAdminService, IDialogService dialogService, ISessionService sessionService)
    {
        _superAdminService = superAdminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadInboxAsync();
    }

    [RelayCommand]
    private async Task LoadInboxAsync()
    {
        ViewMode = "Inbox";
        var userId = _sessionService.CurrentUser?.Id ?? 0;
        SetBusy(true, "Loading inbox...");
        var items = await _superAdminService.GetInboxAsync(userId);
        Messages = new ObservableCollection<Inbox>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task LoadSentAsync()
    {
        ViewMode = "Sent";
        var userId = _sessionService.CurrentUser?.Id ?? 0;
        SetBusy(true, "Loading sent messages...");
        var items = await _superAdminService.GetSentMessagesAsync(userId);
        Messages = new ObservableCollection<Inbox>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(NewSubject) || string.IsNullOrWhiteSpace(NewBody))
        {
            _dialogService.ShowWarning("Subject and body are required.");
            return;
        }

        var msg = new Inbox
        {
            SenderId = _sessionService.CurrentUser?.Id ?? 0,
            ReceiverId = ReceiverId,
            Subject = NewSubject,
            Body = NewBody
        };

        await _superAdminService.SendMessageAsync(msg);
        _dialogService.ShowInfo("Message sent.");
        NewSubject = string.Empty;
        NewBody = string.Empty;
        _ = LoadSentAsync();
    }

    [RelayCommand]
    private async Task MarkAsReadAsync(Inbox message)
    {
        if (!message.IsRead)
        {
            await _superAdminService.MarkMessageAsReadAsync(message.Id);
            _ = LoadInboxAsync();
        }
    }
}
