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
    private string _newSubjectName = string.Empty;

    [ObservableProperty]
    private string _newSubjectCode = string.Empty;

    [ObservableProperty]
    private string _newDescription = string.Empty;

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
    private async Task AddSubjectAsync()
    {
        if (string.IsNullOrWhiteSpace(NewSubjectName))
        {
            _dialogService.ShowWarning("Subject name is required.");
            return;
        }

        var subject = new Subject
        {
            SubjectName = NewSubjectName,
            SubjectCode = NewSubjectCode,
            Description = NewDescription,
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            IsActive = true
        };

        await _adminService.CreateSubjectAsync(subject);
        await LoadSubjectsAsync();
        NewSubjectName = string.Empty;
        NewSubjectCode = string.Empty;
        NewDescription = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteSubjectAsync(Subject subject)
    {
        if (_dialogService.ShowConfirm($"Delete subject '{subject.SubjectName}'?"))
        {
            await _adminService.DeleteSubjectAsync(subject.Id);
            await LoadSubjectsAsync();
        }
    }
}
