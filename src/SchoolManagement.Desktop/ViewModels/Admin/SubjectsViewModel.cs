using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Admin;

public partial class SubjectsViewModel : BaseViewModel
{
    private readonly IAdminService _adminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Subject> _subjects = new();

    [ObservableProperty]
    private Subject? _selectedSubject;

    [ObservableProperty]
    private bool _isEditingSubject;

    [ObservableProperty]
    private string _newSubjectName = string.Empty;

    [ObservableProperty]
    private string _newSubjectCode = string.Empty;

    [ObservableProperty]
    private string _newDescription = string.Empty;

    public string SaveSubjectActionText => IsEditingSubject ? "Update Subject" : "+ Add Subject";

    partial void OnIsEditingSubjectChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveSubjectActionText));
    }

    public SubjectsViewModel(IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
    {
        _adminService = adminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadSubjectsAsync();
    }

    [RelayCommand]
    private async Task LoadSubjectsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading subjects...");
        var items = await _adminService.GetSubjectsAsync(schoolId);
        Subjects = new ObservableCollection<Subject>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private void StartEditSubject(Subject? subject)
    {
        if (subject == null)
            return;

        SelectedSubject = subject;
        NewSubjectName = subject.SubjectName;
        NewSubjectCode = subject.SubjectCode ?? string.Empty;
        NewDescription = subject.Description ?? string.Empty;
        IsEditingSubject = true;
    }

    [RelayCommand]
    private void CancelEditSubject()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveSubjectAsync()
    {
        if (!ValidateRequired(NewSubjectName, "Subject name", _dialogService))
            return;

        if (IsEditingSubject && SelectedSubject != null)
        {
            SelectedSubject.SubjectName = NewSubjectName;
            SelectedSubject.SubjectCode = NewSubjectCode;
            SelectedSubject.Description = NewDescription;

            await _adminService.UpdateSubjectAsync(SelectedSubject);
            _dialogService.ShowInfo("Subject updated.");
        }
        else
        {
            var subject = new Subject
            {
                SubjectName = NewSubjectName,
                SubjectCode = NewSubjectCode,
                Description = NewDescription,
                SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
                IsActive = true
            };

            await _adminService.CreateSubjectAsync(subject);
            _dialogService.ShowInfo("Subject added.");
        }

        await LoadSubjectsAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteSubjectAsync(Subject subject)
    {
        if (_dialogService.ShowConfirm($"Delete subject '{subject.SubjectName}'?"))
        {
            await _adminService.DeleteSubjectAsync(subject.Id);
            await LoadSubjectsAsync();

            if (SelectedSubject?.Id == subject.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedSubject = null;
        IsEditingSubject = false;
        NewSubjectName = string.Empty;
        NewSubjectCode = string.Empty;
        NewDescription = string.Empty;
    }
}
