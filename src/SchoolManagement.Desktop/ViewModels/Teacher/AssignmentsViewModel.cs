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
    private Assignment? _selectedAssignment;

    [ObservableProperty]
    private bool _isEditingAssignment;

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newDescription = string.Empty;

    [ObservableProperty]
    private DateTime _newDueDate = DateTime.Today.AddDays(7);

    [ObservableProperty]
    private int _newMaxMarks = 100;

    public string SaveAssignmentActionText => IsEditingAssignment ? "Update" : "+ Create";

    partial void OnIsEditingAssignmentChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveAssignmentActionText));
    }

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
    private void StartEditAssignment(Assignment? assignment)
    {
        if (assignment == null)
            return;

        SelectedAssignment = assignment;
        SelectedClass = Classes.FirstOrDefault(c => c.Id == assignment.ClassId);
        SelectedSubjectId = assignment.SubjectId ?? 0;
        NewTitle = assignment.Title;
        NewDescription = assignment.Description ?? string.Empty;
        NewDueDate = assignment.DueDate;
        NewMaxMarks = assignment.MaxMarks;
        IsEditingAssignment = true;
    }

    [RelayCommand]
    private void CancelEditAssignment()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveAssignmentAsync()
    {
        if (SelectedClass == null)
        {
            _dialogService.ShowWarning("Class is required.");
            return;
        }

        if (!ValidateRequired(NewTitle, "Title", _dialogService)
            || !ValidatePositive(NewMaxMarks, "Max marks", _dialogService))
        {
            return;
        }

        if (NewDueDate.Date < DateTime.Today)
        {
            _dialogService.ShowWarning("Due date cannot be in the past.");
            return;
        }

        if (IsEditingAssignment && SelectedAssignment != null)
        {
            SelectedAssignment.Title = NewTitle;
            SelectedAssignment.Description = NewDescription;
            SelectedAssignment.ClassId = SelectedClass.Id;
            SelectedAssignment.SubjectId = SelectedSubjectId > 0 ? SelectedSubjectId : null;
            SelectedAssignment.DueDate = NewDueDate;
            SelectedAssignment.MaxMarks = NewMaxMarks;

            await _teacherService.UpdateAssignmentAsync(SelectedAssignment);
            _dialogService.ShowInfo("Assignment updated.");
        }
        else
        {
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
        }

        await LoadAssignmentsAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteAssignmentAsync(Assignment assignment)
    {
        if (_dialogService.ShowConfirm($"Delete assignment '{assignment.Title}'?"))
        {
            await _teacherService.DeleteAssignmentAsync(assignment.Id);
            await LoadAssignmentsAsync();

            if (SelectedAssignment?.Id == assignment.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedAssignment = null;
        IsEditingAssignment = false;
        NewTitle = string.Empty;
        NewDescription = string.Empty;
        NewDueDate = DateTime.Today.AddDays(7);
        NewMaxMarks = 100;
    }
}
