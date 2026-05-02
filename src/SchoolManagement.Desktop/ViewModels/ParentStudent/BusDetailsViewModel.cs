using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.ParentStudent;

public partial class BusDetailsViewModel : BaseViewModel
{
    private readonly IParentStudentService _parentStudentService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<BusDetail> _busDetails = new();

    [ObservableProperty]
    private ObservableCollection<BusSchedule> _busSchedules = new();

    public BusDetailsViewModel(IParentStudentService parentStudentService, IDialogService dialogService, ISessionService sessionService)
    {
        _parentStudentService = parentStudentService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadBusDataAsync();
    }

    [RelayCommand]
    private async Task LoadBusDataAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading bus details...");
        var details = await _parentStudentService.GetBusDetailsAsync(schoolId);
        BusDetails = new ObservableCollection<BusDetail>(details);
        var schedules = await _parentStudentService.GetBusSchedulesAsync(schoolId);
        BusSchedules = new ObservableCollection<BusSchedule>(schedules);
        SetBusy(false);
    }
}
