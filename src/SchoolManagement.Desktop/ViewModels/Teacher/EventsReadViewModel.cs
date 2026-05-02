using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class EventsReadViewModel : BaseViewModel
{
    private readonly ITeacherService _teacherService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private ObservableCollection<Event> _events = new();

    public EventsReadViewModel(ITeacherService teacherService, ISessionService sessionService)
    {
        _teacherService = teacherService;
        _sessionService = sessionService;
        _ = LoadEventsAsync();
    }

    [RelayCommand]
    private async Task LoadEventsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _teacherService.GetEventsAsync(schoolId);
        Events = new ObservableCollection<Event>(items);
    }
}
