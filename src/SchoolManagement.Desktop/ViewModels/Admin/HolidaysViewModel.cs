using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Admin;

public partial class HolidaysViewModel : BaseViewModel
{
    private readonly IAdminService _adminService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<Holiday> _holidays = new();
    [ObservableProperty] private string _newHolidayName = string.Empty;
    [ObservableProperty] private DateTime _newDate = DateTime.Today;
    [ObservableProperty] private string _newDescription = string.Empty;

    public HolidaysViewModel(IAdminService adminService, ISessionService sessionService, IDialogService dialogService)
    {
        _adminService = adminService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadHolidaysAsync();
    }

    [RelayCommand]
    private async Task LoadHolidaysAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _adminService.GetHolidaysAsync(schoolId);
        Holidays = new ObservableCollection<Holiday>(items);
    }

    [RelayCommand]
    private async Task AddHolidayAsync()
    {
        if (string.IsNullOrWhiteSpace(NewHolidayName))
        {
            _dialogService.ShowWarning("Holiday name is required.");
            return;
        }
        var holiday = new Holiday
        {
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            HolidayName = NewHolidayName,
            Date = NewDate,
            Description = NewDescription
        };
        await _adminService.CreateHolidayAsync(holiday);
        await LoadHolidaysAsync();
        NewHolidayName = string.Empty;
        NewDescription = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteHolidayAsync(Holiday holiday)
    {
        if (_dialogService.ShowConfirm($"Delete holiday '{holiday.HolidayName}'?"))
        {
            await _adminService.DeleteHolidayAsync(holiday.Id);
            await LoadHolidaysAsync();
        }
    }
}
