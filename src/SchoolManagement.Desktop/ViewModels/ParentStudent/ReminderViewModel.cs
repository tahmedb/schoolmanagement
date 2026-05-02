using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.ParentStudent;

public partial class ReminderViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<Reminder> _reminders = new();
    [ObservableProperty] private string _newTitle = string.Empty;
    [ObservableProperty] private string _newDescription = string.Empty;
    [ObservableProperty] private DateTime _newReminderDate = DateTime.Today.AddDays(1);

    public ReminderViewModel(IPrincipalService principalService, ISessionService sessionService, IDialogService dialogService)
    {
        _principalService = principalService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadRemindersAsync();
    }

    [RelayCommand]
    private async Task LoadRemindersAsync()
    {
        var userId = _sessionService.CurrentUser?.Id ?? 0;
        var items = await _principalService.GetRemindersAsync(userId);
        Reminders = new ObservableCollection<Reminder>(items);
    }

    [RelayCommand]
    private async Task AddReminderAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            _dialogService.ShowWarning("Title is required.");
            return;
        }
        var reminder = new Reminder
        {
            UserId = _sessionService.CurrentUser?.Id ?? 0,
            Title = NewTitle,
            Description = NewDescription,
            ReminderDate = NewReminderDate
        };
        await _principalService.CreateReminderAsync(reminder);
        await LoadRemindersAsync();
        NewTitle = string.Empty;
        NewDescription = string.Empty;
    }

    [RelayCommand]
    private async Task CompleteReminderAsync(Reminder reminder)
    {
        await _principalService.CompleteReminderAsync(reminder.Id);
        await LoadRemindersAsync();
    }
}
