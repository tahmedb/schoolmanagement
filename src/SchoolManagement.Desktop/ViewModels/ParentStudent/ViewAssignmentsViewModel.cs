using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.ParentStudent;

public partial class ViewAssignmentsViewModel : BaseViewModel
{
    private readonly IParentStudentService _parentStudentService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private ObservableCollection<Assignment> _assignments = new();

    public ViewAssignmentsViewModel(IParentStudentService parentStudentService, ISessionService sessionService)
    {
        _parentStudentService = parentStudentService;
        _sessionService = sessionService;
        _ = LoadAssignmentsAsync();
    }

    [RelayCommand]
    private async Task LoadAssignmentsAsync()
    {
        var classId = await ResolveClassIdAsync();
        if (classId <= 0)
        {
            Assignments = new ObservableCollection<Assignment>();
            return;
        }

        SetBusy(true, "Loading assignments...");
        var items = await _parentStudentService.GetAssignmentsAsync(classId);
        Assignments = new ObservableCollection<Assignment>(items);
        SetBusy(false);
    }

    private async Task<int> ResolveClassIdAsync()
    {
        var student = await ResolveStudentAsync();
        return student?.ClassId ?? 0;
    }

    private async Task<Student?> ResolveStudentAsync()
    {
        var userId = _sessionService.CurrentUser?.Id ?? 0;
        if (userId == 0)
            return null;

        if (_sessionService.CurrentRole == Role.Parent)
        {
            var students = await _parentStudentService.GetStudentsByParentUserIdAsync(userId);
            return students.FirstOrDefault();
        }

        return await _parentStudentService.GetStudentByUserIdAsync(userId);
    }
}
