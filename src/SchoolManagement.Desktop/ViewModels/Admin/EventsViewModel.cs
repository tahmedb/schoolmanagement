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
    private Event? _selectedEvent;

    [ObservableProperty]
    private bool _isEditingEvent;

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newDescription = string.Empty;

    [ObservableProperty]
    private DateTime _newEventDate = DateTime.Today.AddDays(1);

    [ObservableProperty]
    private string _newLocation = string.Empty;

    public string SaveEventActionText => IsEditingEvent ? "Update Event" : "+ Add Event";

    partial void OnIsEditingEventChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveEventActionText));
    }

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
    private void StartEditEvent(Event? evt)
    {
        if (evt == null)
            return;

        SelectedEvent = evt;
        NewTitle = evt.Title;
        NewDescription = evt.Description ?? string.Empty;
        NewEventDate = evt.EventDate;
        NewLocation = evt.Location ?? string.Empty;
        IsEditingEvent = true;
    }

    [RelayCommand]
    private void CancelEditEvent()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveEventAsync()
    {
        if (!ValidateRequired(NewTitle, "Event title", _dialogService))
            return;

        if (NewEventDate.Date < DateTime.Today)
        {
            _dialogService.ShowWarning("Event date cannot be in the past.");
            return;
        }

        if (IsEditingEvent && SelectedEvent != null)
        {
            SelectedEvent.Title = NewTitle;
            SelectedEvent.Description = NewDescription;
            SelectedEvent.EventDate = NewEventDate;
            SelectedEvent.Location = NewLocation;

            await _adminService.UpdateEventAsync(SelectedEvent);
            _dialogService.ShowInfo("Event updated.");
        }
        else
        {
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
            _dialogService.ShowInfo("Event added.");
        }

        await LoadEventsAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteEventAsync(Event evt)
    {
        if (_dialogService.ShowConfirm($"Delete event '{evt.Title}'?"))
        {
            await _adminService.DeleteEventAsync(evt.Id);
            await LoadEventsAsync();

            if (SelectedEvent?.Id == evt.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedEvent = null;
        IsEditingEvent = false;
        NewTitle = string.Empty;
        NewDescription = string.Empty;
        NewLocation = string.Empty;
        NewEventDate = DateTime.Today.AddDays(1);
    }
}
