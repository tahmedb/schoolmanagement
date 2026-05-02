using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class StudyMaterialViewModel : BaseViewModel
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
    private ObservableCollection<StudyMaterial> _materials = new();

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newDescription = string.Empty;

    [ObservableProperty]
    private string _newMaterialType = "PDF";

    public StudyMaterialViewModel(ITeacherService teacherService, IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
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

    [RelayCommand]
    private async Task LoadMaterialsAsync()
    {
        SetBusy(true, "Loading materials...");
        var items = await _teacherService.GetStudyMaterialsAsync(SelectedClass?.Id, SelectedSubjectId > 0 ? SelectedSubjectId : null);
        Materials = new ObservableCollection<StudyMaterial>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task CreateMaterialAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            _dialogService.ShowWarning("Title is required.");
            return;
        }

        var material = new StudyMaterial
        {
            Title = NewTitle,
            Description = NewDescription,
            ClassId = SelectedClass?.Id,
            SubjectId = SelectedSubjectId > 0 ? SelectedSubjectId : null,
            PostedByUserId = _sessionService.CurrentUser?.Id ?? 0,
            MaterialType = NewMaterialType
        };

        await _teacherService.CreateStudyMaterialAsync(material);
        _dialogService.ShowInfo("Material uploaded.");
        NewTitle = string.Empty;
        NewDescription = string.Empty;
        await LoadMaterialsAsync();
    }

    [RelayCommand]
    private async Task DeleteMaterialAsync(StudyMaterial material)
    {
        if (_dialogService.ShowConfirm($"Delete material '{material.Title}'?"))
        {
            await _teacherService.DeleteStudyMaterialAsync(material.Id);
            await LoadMaterialsAsync();
        }
    }
}
