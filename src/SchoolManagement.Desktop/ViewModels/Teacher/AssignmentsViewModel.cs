using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class AssignmentsViewModel : BaseViewModel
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
    private ObservableCollection<Assignment> _assignments = new();

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newDescription = string.Empty;

    [ObservableProperty]
    private DateTime _newDueDate = DateTime.Today.AddDays(7);

    [ObservableProperty]
    private int _newMaxMarks = 100;

    public AssignmentsViewModel(ITeacherService teacherService, IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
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
            _ = LoadAssignmentsAsync();
    }

    [RelayCommand]
    private async Task LoadAssignmentsAsync()
    {
        if (SelectedClass == null) return;
        SetBusy(true, "Loading assignments...");
        var items = await _teacherService.GetAssignmentsAsync(SelectedClass.Id, SelectedSubjectId > 0 ? SelectedSubjectId : null);
        Assignments = new ObservableCollection<Assignment>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task CreateAssignmentAsync()
    {
        if (SelectedClass == null || string.IsNullOrWhiteSpace(NewTitle))
        {
            _dialogService.ShowWarning("Class and title are required.");
            return;
        }

        var assignment = new Assignment
        {
            Title = NewTitle,
            Description = NewDescription,
            ClassId = SelectedClass.Id,
            SubjectId = SelectedSubjectId > 0 ? SelectedSubjectId : null,
            PostedByUserId = _sessionService.CurrentUser?.Id ?? 0,
            DueDate = NewDueDate,
            MaxMarks = NewMaxMarks
        };

        await _teacherService.CreateAssignmentAsync(assignment);
        _dialogService.ShowInfo("Assignment created.");
        NewTitle = string.Empty;
        NewDescription = string.Empty;
        await LoadAssignmentsAsync();
    }

    [RelayCommand]
    private async Task DeleteAssignmentAsync(Assignment assignment)
    {
        if (_dialogService.ShowConfirm($"Delete assignment '{assignment.Title}'?"))
        {
            await _teacherService.DeleteAssignmentAsync(assignment.Id);
            await LoadAssignmentsAsync();
        }
    }
}
