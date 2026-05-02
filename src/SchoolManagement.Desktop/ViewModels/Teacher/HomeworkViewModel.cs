using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class HomeworkViewModel : BaseViewModel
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
    private ObservableCollection<Homework> _homeworkList = new();

    [ObservableProperty]
    private Homework? _selectedHomework;

    [ObservableProperty]
    private bool _isEditingHomework;

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newDescription = string.Empty;

    [ObservableProperty]
    private DateTime _newDueDate = DateTime.Today.AddDays(3);

    public string SaveHomeworkActionText => IsEditingHomework ? "Update" : "+ Assign";

    partial void OnIsEditingHomeworkChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveHomeworkActionText));
    }

    public HomeworkViewModel(ITeacherService teacherService, IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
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
            _ = LoadHomeworkAsync();
    }

    [RelayCommand]
    private async Task LoadHomeworkAsync()
    {
        if (SelectedClass == null) return;
        SetBusy(true, "Loading homework...");
        var items = await _teacherService.GetHomeworkAsync(SelectedClass.Id, SelectedSubjectId > 0 ? SelectedSubjectId : null);
        HomeworkList = new ObservableCollection<Homework>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private void StartEditHomework(Homework? homework)
    {
        if (homework == null)
            return;

        SelectedHomework = homework;
        SelectedClass = Classes.FirstOrDefault(c => c.Id == homework.ClassId);
        SelectedSubjectId = homework.SubjectId ?? 0;
        NewTitle = homework.Title;
        NewDescription = homework.Description ?? string.Empty;
        NewDueDate = homework.DueDate;
        IsEditingHomework = true;
    }

    [RelayCommand]
    private void CancelEditHomework()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveHomeworkAsync()
    {
        if (SelectedClass == null)
        {
            _dialogService.ShowWarning("Class is required.");
            return;
        }

        if (!ValidateRequired(NewTitle, "Title", _dialogService))
            return;

        if (NewDueDate.Date < DateTime.Today)
        {
            _dialogService.ShowWarning("Due date cannot be in the past.");
            return;
        }

        if (IsEditingHomework && SelectedHomework != null)
        {
            SelectedHomework.Title = NewTitle;
            SelectedHomework.Description = NewDescription;
            SelectedHomework.ClassId = SelectedClass.Id;
            SelectedHomework.SubjectId = SelectedSubjectId > 0 ? SelectedSubjectId : null;
            SelectedHomework.DueDate = NewDueDate;

            await _teacherService.UpdateHomeworkAsync(SelectedHomework);
            _dialogService.ShowInfo("Homework updated.");
        }
        else
        {
            var homework = new Homework
            {
                Title = NewTitle,
                Description = NewDescription,
                ClassId = SelectedClass.Id,
                SubjectId = SelectedSubjectId > 0 ? SelectedSubjectId : null,
                PostedByUserId = _sessionService.CurrentUser?.Id ?? 0,
                DueDate = NewDueDate
            };

            await _teacherService.CreateHomeworkAsync(homework);
            _dialogService.ShowInfo("Homework assigned.");
        }

        await LoadHomeworkAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteHomeworkAsync(Homework homework)
    {
        if (_dialogService.ShowConfirm($"Delete homework '{homework.Title}'?"))
        {
            await _teacherService.DeleteHomeworkAsync(homework.Id);
            await LoadHomeworkAsync();

            if (SelectedHomework?.Id == homework.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedHomework = null;
        IsEditingHomework = false;
        NewTitle = string.Empty;
        NewDescription = string.Empty;
        NewDueDate = DateTime.Today.AddDays(3);
    }
}
