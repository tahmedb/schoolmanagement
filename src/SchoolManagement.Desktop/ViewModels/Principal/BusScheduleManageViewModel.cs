using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class BusScheduleManageViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<BusSchedule> _schedules = new();
    [ObservableProperty] private string _newRouteName = string.Empty;
    [ObservableProperty] private string _newPickupTime = "08:00";
    [ObservableProperty] private string _newDropTime = "15:00";
    [ObservableProperty] private string _newDriverName = string.Empty;
    [ObservableProperty] private string _newDriverPhone = string.Empty;

    public BusScheduleManageViewModel(IPrincipalService principalService, ISessionService sessionService, IDialogService dialogService)
    {
        _principalService = principalService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadSchedulesAsync();
    }

    [RelayCommand]
    private async Task LoadSchedulesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _principalService.GetBusSchedulesAsync(schoolId);
        Schedules = new ObservableCollection<BusSchedule>(items);
    }

    [RelayCommand]
    private async Task AddScheduleAsync()
    {
        if (string.IsNullOrWhiteSpace(NewRouteName))
        {
            _dialogService.ShowWarning("Route name is required.");
            return;
        }
        var schedule = new BusSchedule
        {
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            RouteName = NewRouteName,
            PickupTime = TimeSpan.TryParse(NewPickupTime, out var pickup) ? pickup : TimeSpan.Zero,
            DropTime = TimeSpan.TryParse(NewDropTime, out var drop) ? drop : TimeSpan.Zero,
            DriverName = NewDriverName,
            DriverPhone = NewDriverPhone
        };
        await _principalService.CreateBusScheduleAsync(schedule);
        await LoadSchedulesAsync();
        NewRouteName = string.Empty;
        NewPickupTime = "08:00";
        NewDropTime = "15:00";
        NewDriverName = string.Empty;
        NewDriverPhone = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteScheduleAsync(BusSchedule schedule)
    {
        if (_dialogService.ShowConfirm($"Delete schedule '{schedule.RouteName}'?"))
        {
            await _principalService.DeleteBusScheduleAsync(schedule.Id);
            await LoadSchedulesAsync();
        }
    }
}
