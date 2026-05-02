using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.ParentStudent;

public partial class TeacherDetailViewModel : BaseViewModel
{
    private readonly IParentStudentService _parentStudentService;
    private readonly ISessionService _sessionService;

    private ObservableCollection<SchoolManagement.Domain.Entities.Admin.Teacher> _teachers = new();
    public ObservableCollection<SchoolManagement.Domain.Entities.Admin.Teacher> Teachers
    {
        get => _teachers;
        set => SetProperty(ref _teachers, value);
    }

    public TeacherDetailViewModel(IParentStudentService parentStudentService, ISessionService sessionService)
    {
        _parentStudentService = parentStudentService;
        _sessionService = sessionService;
        _ = LoadTeachersAsync();
    }

    [RelayCommand]
    private async Task LoadTeachersAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading teachers...");
        var items = await _parentStudentService.GetTeacherDetailsAsync(schoolId);
        Teachers = new ObservableCollection<SchoolManagement.Domain.Entities.Admin.Teacher>(items);
        SetBusy(false);
    }
}
