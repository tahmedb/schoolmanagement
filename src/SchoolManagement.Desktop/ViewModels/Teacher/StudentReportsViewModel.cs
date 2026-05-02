using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class StudentReportsViewModel : BaseViewModel
{
    private readonly ITeacherService _teacherService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private ObservableCollection<StudentReport> _reports = new();
    [ObservableProperty] private int _studentId;

    public StudentReportsViewModel(ITeacherService teacherService, ISessionService sessionService)
    {
        _teacherService = teacherService;
        _sessionService = sessionService;
    }

    [RelayCommand]
    private async Task LoadReportsAsync()
    {
        if (StudentId <= 0) return;
        SetBusy(true, "Loading reports...");
        var items = await _teacherService.GetStudentReportsAsync(StudentId);
        Reports = new ObservableCollection<StudentReport>(items);
        SetBusy(false);
    }
}
