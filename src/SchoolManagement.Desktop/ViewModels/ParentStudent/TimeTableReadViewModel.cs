using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.ParentStudent;

public partial class TimeTableReadViewModel : BaseViewModel
{
    private readonly IParentStudentService _parentStudentService;
    private readonly ISessionService _sessionService;
    private readonly IAdminService _adminService;

    [ObservableProperty] private ObservableCollection<TimeTable> _entries = new();
    [ObservableProperty] private ObservableCollection<Class> _classes = new();
    [ObservableProperty] private Class? _selectedClass;

    public TimeTableReadViewModel(IParentStudentService parentStudentService, ISessionService sessionService, IAdminService adminService)
    {
        _parentStudentService = parentStudentService;
        _sessionService = sessionService;
        _adminService = adminService;
        _ = LoadClassesAsync();
    }

    private async Task LoadClassesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _adminService.GetClassesAsync(schoolId);
        Classes = new ObservableCollection<Class>(items);

        var classId = await ResolveClassIdAsync();
        if (classId > 0)
        {
            SelectedClass = Classes.FirstOrDefault(c => c.Id == classId);
        }

        await LoadTimeTableAsync();
    }

    [RelayCommand]
    private async Task LoadTimeTableAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _parentStudentService.GetTimeTableAsync(schoolId, SelectedClass?.Id);
        Entries = new ObservableCollection<TimeTable>(items);
    }

    private async Task<int> ResolveClassIdAsync()
    {
        var userId = _sessionService.CurrentUser?.Id ?? 0;
        if (userId == 0)
            return 0;

        if (_sessionService.CurrentRole == Role.Parent)
        {
            var students = await _parentStudentService.GetStudentsByParentUserIdAsync(userId);
            return students.FirstOrDefault()?.ClassId ?? 0;
        }

        var student = await _parentStudentService.GetStudentByUserIdAsync(userId);
        return student?.ClassId ?? 0;
    }
}
