using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class ExamScheduleReadViewModel : BaseViewModel
{
    private readonly ITeacherService _teacherService;
    private readonly ISessionService _sessionService;
    private readonly IAdminService _adminService;

    [ObservableProperty] private ObservableCollection<ExamSchedule> _examSchedules = new();
    [ObservableProperty] private ObservableCollection<Class> _classes = new();
    [ObservableProperty] private Class? _selectedClass;

    public ExamScheduleReadViewModel(ITeacherService teacherService, ISessionService sessionService, IAdminService adminService)
    {
        _teacherService = teacherService;
        _sessionService = sessionService;
        _adminService = adminService;
        _ = LoadClassesAsync();
    }

    private async Task LoadClassesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _adminService.GetClassesAsync(schoolId);
        Classes = new ObservableCollection<Class>(items);
        _ = LoadExamSchedulesAsync();
    }

    [RelayCommand]
    private async Task LoadExamSchedulesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _teacherService.GetExamSchedulesAsync(schoolId, SelectedClass?.Id);
        ExamSchedules = new ObservableCollection<ExamSchedule>(items);
    }
}
