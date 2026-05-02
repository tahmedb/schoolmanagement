using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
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
        SetBusy(true, "Loading exam schedules...");
        var items = await _parentStudentService.GetExamSchedulesAsync(schoolId);
        ExamSchedules = new ObservableCollection<ExamSchedule>(items);
        SetBusy(false);
    }
}
