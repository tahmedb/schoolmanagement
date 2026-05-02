using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class TeacherTimeTableViewModel : BaseViewModel
{
    private readonly ITeacherService _teacherService;
    private readonly ISessionService _sessionService;
    private readonly IAdminService _adminService;

    [ObservableProperty] private ObservableCollection<Class> _classes = new();
    [ObservableProperty] private Class? _selectedClass;
    [ObservableProperty] private ObservableCollection<TimeTable> _entries = new();

    public TeacherTimeTableViewModel(ITeacherService teacherService, ISessionService sessionService, IAdminService adminService)
    {
        _teacherService = teacherService;
        _sessionService = sessionService;
        _adminService = adminService;
        _ = LoadClassesAsync();
    }

    [RelayCommand]
    private async Task LoadClassesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _adminService.GetClassesAsync(schoolId);
        Classes = new ObservableCollection<Class>(items);
    }

    [RelayCommand]
    private async Task LoadTimeTableAsync()
    {
        if (SelectedClass == null) return;
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading timetable...");
        var items = await _teacherService.GetTimeTableAsync(schoolId, SelectedClass.Id);
        Entries = new ObservableCollection<TimeTable>(items);
        SetBusy(false);
    }
}
