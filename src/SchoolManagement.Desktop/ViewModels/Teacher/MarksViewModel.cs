using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class MarksViewModel : BaseViewModel
{
    private readonly ITeacherService _teacherService;
    private readonly IAdminService _adminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Class> _classes = new();

    [ObservableProperty]
    private Class? _selectedClass;

    [ObservableProperty]
    private ObservableCollection<Subject> _subjects = new();

    [ObservableProperty]
    private int _selectedSubjectId;

    [ObservableProperty]
    private string _examName = "Mid Term";

    [ObservableProperty]
    private ObservableCollection<Mark> _marks = new();

    [ObservableProperty]
    private ObservableCollection<Domain.Entities.Admin.Student> _students = new();

    [ObservableProperty]
    private Domain.Entities.Admin.Student? _selectedStudent;

    [ObservableProperty]
    private decimal _newScore;

    [ObservableProperty]
    private int _newMaxMarks = 100;

    public MarksViewModel(ITeacherService teacherService, IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
    {
        _teacherService = teacherService;
        _adminService = adminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadInitialAsync();
    }

    private async Task LoadInitialAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        Classes = new ObservableCollection<Class>(await _adminService.GetClassesAsync(schoolId));
        Subjects = new ObservableCollection<Subject>(await _adminService.GetSubjectsAsync(schoolId));
    }

    partial void OnSelectedClassChanged(Class? value)
    {
        if (value != null)
            _ = LoadMarksAsync();
    }

    partial void OnSelectedSubjectIdChanged(int value)
    {
        _ = LoadMarksAsync();
    }

    [RelayCommand]
    private async Task LoadMarksAsync()
    {
        if (SelectedClass == null || SelectedSubjectId == 0) return;
        SetBusy(true, "Loading marks...");
        var items = await _teacherService.GetMarksByClassAsync(SelectedClass.Id, SelectedSubjectId, ExamName);
        Marks = new ObservableCollection<Mark>(items);

        var allStudents = await _adminService.GetStudentsBySchoolAsync(_sessionService.CurrentUser?.SchoolId ?? 0);
        Students = new ObservableCollection<Domain.Entities.Admin.Student>(
            allStudents.Where(s => s.ClassId == SelectedClass.Id));
        SetBusy(false);
    }

    [RelayCommand]
    private async Task EnterMarkAsync()
    {
        if (SelectedStudent == null || SelectedSubjectId == 0 || string.IsNullOrWhiteSpace(ExamName))
        {
            _dialogService.ShowWarning("Student, subject, and exam name are required.");
            return;
        }

        var mark = new Mark
        {
            StudentId = SelectedStudent.Id,
            SubjectId = SelectedSubjectId,
            ExamName = ExamName,
            Score = NewScore,
            MaxMarks = NewMaxMarks,
            EnteredByUserId = _sessionService.CurrentUser?.Id ?? 0
        };

        await _teacherService.EnterMarkAsync(mark);
        _dialogService.ShowInfo("Mark entered.");
        NewScore = 0;
        await LoadMarksAsync();
    }
}
