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
    [ObservableProperty] private Holiday? _selectedHoliday;
    [ObservableProperty] private bool _isEditingHoliday;
    [ObservableProperty] private string _newHolidayName = string.Empty;
    [ObservableProperty] private DateTime _newDate = DateTime.Today;
    [ObservableProperty] private string _newDescription = string.Empty;

    public string SaveHolidayActionText => IsEditingHoliday ? "Update" : "+ Add";

    partial void OnIsEditingHolidayChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveHolidayActionText));
    }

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
    private void StartEditHoliday(Holiday? holiday)
    {
        if (holiday == null)
            return;

        SelectedHoliday = holiday;
        NewHolidayName = holiday.HolidayName;
        NewDate = holiday.Date;
        NewDescription = holiday.Description ?? string.Empty;
        IsEditingHoliday = true;
    }

    [RelayCommand]
    private void CancelEditHoliday()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveHolidayAsync()
    {
        if (!ValidateRequired(NewHolidayName, "Holiday name", _dialogService))
            return;

        if (IsEditingHoliday && SelectedHoliday != null)
        {
            SelectedHoliday.HolidayName = NewHolidayName;
            SelectedHoliday.Date = NewDate;
            SelectedHoliday.Description = NewDescription;

            await _adminService.UpdateHolidayAsync(SelectedHoliday);
            _dialogService.ShowInfo("Holiday updated.");
        }
        else
        {
            var holiday = new Holiday
            {
                SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
                HolidayName = NewHolidayName,
                Date = NewDate,
                Description = NewDescription
            };

            await _adminService.CreateHolidayAsync(holiday);
            _dialogService.ShowInfo("Holiday added.");
        }

        await LoadHolidaysAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteHolidayAsync(Holiday holiday)
    {
        if (_dialogService.ShowConfirm($"Delete holiday '{holiday.HolidayName}'?"))
        {
            await _adminService.DeleteHolidayAsync(holiday.Id);
            await LoadHolidaysAsync();

            if (SelectedHoliday?.Id == holiday.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedHoliday = null;
        IsEditingHoliday = false;
        NewHolidayName = string.Empty;
        NewDate = DateTime.Today;
        NewDescription = string.Empty;
    }
}
