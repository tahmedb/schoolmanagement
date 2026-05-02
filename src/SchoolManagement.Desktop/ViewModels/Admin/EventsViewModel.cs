using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Admin;

public partial class EventsViewModel : BaseViewModel
{
    private readonly IAdminService _adminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Event> _events = new();

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newDescription = string.Empty;

    [ObservableProperty]
    private DateTime _newEventDate = DateTime.Today.AddDays(1);

    [ObservableProperty]
    private string _newLocation = string.Empty;

    public EventsViewModel(IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
    {
        _adminService = adminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadEventsAsync();
    }

    [RelayCommand]
    private async Task LoadEventsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading events...");
        var items = await _adminService.GetEventsAsync(schoolId);
        Events = new ObservableCollection<Event>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task AddEventAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            _dialogService.ShowWarning("Event title is required.");
            return;
        }

        var evt = new Event
        {
            Title = NewTitle,
            Description = NewDescription,
            EventDate = NewEventDate,
            Location = NewLocation,
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            CreatedByUserId = _sessionService.CurrentUser?.Id ?? 0
        };

        await _adminService.CreateEventAsync(evt);
        await LoadEventsAsync();
        NewTitle = string.Empty;
        NewDescription = string.Empty;
        NewLocation = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteEventAsync(Event evt)
    {
        if (_dialogService.ShowConfirm($"Delete event '{evt.Title}'?"))
        {
            await _adminService.DeleteEventAsync(evt.Id);
            await LoadEventsAsync();
        }
    }
}
