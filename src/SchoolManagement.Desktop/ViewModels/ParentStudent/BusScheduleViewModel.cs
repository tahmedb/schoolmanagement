using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.ParentStudent;

public partial class BusScheduleViewModel : BaseViewModel
{
    private readonly IParentStudentService _parentStudentService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private ObservableCollection<BusSchedule> _busSchedules = new();

    public BusScheduleViewModel(IParentStudentService parentStudentService, ISessionService sessionService)
    {
        _parentStudentService = parentStudentService;
        _sessionService = sessionService;
        _ = LoadBusSchedulesAsync();
    }

    [RelayCommand]
    private async Task LoadBusSchedulesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading bus schedules...");
        var items = await _parentStudentService.GetBusSchedulesAsync(schoolId);
        BusSchedules = new ObservableCollection<BusSchedule>(items);
        SetBusy(false);
    }
}
