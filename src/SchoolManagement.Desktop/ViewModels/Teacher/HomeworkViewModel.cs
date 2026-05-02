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
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newDescription = string.Empty;

    [ObservableProperty]
    private DateTime _newDueDate = DateTime.Today.AddDays(3);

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
    private async Task CreateHomeworkAsync()
    {
        if (SelectedClass == null || string.IsNullOrWhiteSpace(NewTitle))
        {
            _dialogService.ShowWarning("Class and title are required.");
            return;
        }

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
        NewTitle = string.Empty;
        NewDescription = string.Empty;
        await LoadHomeworkAsync();
    }

    [RelayCommand]
    private async Task DeleteHomeworkAsync(Homework homework)
    {
        if (_dialogService.ShowConfirm($"Delete homework '{homework.Title}'?"))
        {
            await _teacherService.DeleteHomeworkAsync(homework.Id);
            await LoadHomeworkAsync();
        }
    }
}
