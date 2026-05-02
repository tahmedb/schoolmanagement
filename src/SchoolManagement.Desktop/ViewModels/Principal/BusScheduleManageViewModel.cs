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
    [ObservableProperty] private BusSchedule? _selectedSchedule;
    [ObservableProperty] private bool _isEditingSchedule;
    [ObservableProperty] private string _newRouteName = string.Empty;
    [ObservableProperty] private string _newPickupTime = "08:00";
    [ObservableProperty] private string _newDropTime = "15:00";
    [ObservableProperty] private string _newDriverName = string.Empty;
    [ObservableProperty] private string _newDriverPhone = string.Empty;

    public string SaveScheduleActionText => IsEditingSchedule ? "Update" : "+ Add";

    partial void OnIsEditingScheduleChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveScheduleActionText));
    }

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
    private void StartEditSchedule(BusSchedule? schedule)
    {
        if (schedule == null)
            return;

        SelectedSchedule = schedule;
        NewRouteName = schedule.RouteName;
        NewPickupTime = schedule.PickupTime.ToString(@"hh\:mm");
        NewDropTime = schedule.DropTime.ToString(@"hh\:mm");
        NewDriverName = schedule.DriverName ?? string.Empty;
        NewDriverPhone = schedule.DriverPhone ?? string.Empty;
        IsEditingSchedule = true;
    }

    [RelayCommand]
    private void CancelEditSchedule()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveScheduleAsync()
    {
        if (!ValidateRequired(NewRouteName, "Route name", _dialogService)
            || !ValidatePhone(NewDriverPhone, "Driver phone", _dialogService)
            || !TryParseTime(NewPickupTime, "Pickup time", _dialogService, out var pickup)
            || !TryParseTime(NewDropTime, "Drop time", _dialogService, out var drop))
        {
            return;
        }

        if (pickup >= drop)
        {
            _dialogService.ShowWarning("Pickup time must be earlier than drop time.");
            return;
        }

        if (IsEditingSchedule && SelectedSchedule != null)
        {
            SelectedSchedule.RouteName = NewRouteName;
            SelectedSchedule.PickupTime = pickup;
            SelectedSchedule.DropTime = drop;
            SelectedSchedule.DriverName = NewDriverName;
            SelectedSchedule.DriverPhone = NewDriverPhone;

            await _principalService.UpdateBusScheduleAsync(SelectedSchedule);
            _dialogService.ShowInfo("Schedule updated.");
        }
        else
        {
            var schedule = new BusSchedule
            {
                SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
                RouteName = NewRouteName,
                PickupTime = pickup,
                DropTime = drop,
                DriverName = NewDriverName,
                DriverPhone = NewDriverPhone
            };

            await _principalService.CreateBusScheduleAsync(schedule);
            _dialogService.ShowInfo("Schedule added.");
        }

        await LoadSchedulesAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteScheduleAsync(BusSchedule schedule)
    {
        if (_dialogService.ShowConfirm($"Delete schedule '{schedule.RouteName}'?"))
        {
            await _principalService.DeleteBusScheduleAsync(schedule.Id);
            await LoadSchedulesAsync();

            if (SelectedSchedule?.Id == schedule.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedSchedule = null;
        IsEditingSchedule = false;
        NewRouteName = string.Empty;
        NewPickupTime = "08:00";
        NewDropTime = "15:00";
        NewDriverName = string.Empty;
        NewDriverPhone = string.Empty;
    }
}
