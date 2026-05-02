using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class TeacherDetailViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly ISessionService _sessionService;

    private ObservableCollection<SchoolManagement.Domain.Entities.Admin.Teacher> _teachers = new();
    public ObservableCollection<SchoolManagement.Domain.Entities.Admin.Teacher> Teachers
    {
        get => _teachers;
        set => SetProperty(ref _teachers, value);
    }

    public TeacherDetailViewModel(IPrincipalService principalService, ISessionService sessionService)
    {
        _principalService = principalService;
        _sessionService = sessionService;
        _ = LoadTeachersAsync();
    }

    [RelayCommand]
    private async Task LoadTeachersAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading teachers...");
        var items = await _principalService.GetTeacherDetailsAsync(schoolId);
        Teachers = new ObservableCollection<SchoolManagement.Domain.Entities.Admin.Teacher>(items);
        SetBusy(false);
    }
}
