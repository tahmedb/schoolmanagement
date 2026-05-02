using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.ParentStudent;

public partial class ExamDetailsViewModel : BaseViewModel
{
    private readonly IParentStudentService _parentStudentService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<ExamSchedule> _examSchedules = new();

    public ExamDetailsViewModel(IParentStudentService parentStudentService, IDialogService dialogService, ISessionService sessionService)
    {
        _parentStudentService = parentStudentService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadExamSchedulesAsync();
    }

    [RelayCommand]
    private async Task LoadExamSchedulesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var classId = await ResolveClassIdAsync();

        SetBusy(true, "Loading exam schedules...");
        var items = await _parentStudentService.GetExamSchedulesAsync(schoolId, classId > 0 ? classId : null);
        ExamSchedules = new ObservableCollection<ExamSchedule>(items);
        SetBusy(false);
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
