using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class AttendanceViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly IAdminService _adminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Class> _classes = new();

    [ObservableProperty]
    private Class? _selectedClass;

    [ObservableProperty]
    private DateTime _selectedDate = DateTime.Today;

    [ObservableProperty]
    private ObservableCollection<Attendance> _attendanceRecords = new();

    public AttendanceViewModel(IPrincipalService principalService, IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
    {
        _principalService = principalService;
        _adminService = adminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadClassesAsync();
    }

    [RelayCommand]
    private async Task LoadClassesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _adminService.GetClassesAsync(schoolId);
        Classes = new ObservableCollection<Class>(items);
    }

    partial void OnSelectedClassChanged(Class? value)
    {
        if (value != null)
            _ = LoadAttendanceAsync();
    }

    partial void OnSelectedDateChanged(DateTime value)
    {
        if (SelectedClass != null)
            _ = LoadAttendanceAsync();
    }

    [RelayCommand]
    private async Task LoadAttendanceAsync()
    {
        if (SelectedClass == null) return;
        SetBusy(true, "Loading attendance...");
        var items = await _principalService.GetAttendanceByClassAsync(SelectedClass.Id, SelectedDate);
        AttendanceRecords = new ObservableCollection<Attendance>(items);
        SetBusy(false);
    }
}
