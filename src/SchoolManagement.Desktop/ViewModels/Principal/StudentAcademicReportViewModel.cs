using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class StudentAcademicReportViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<StudentReport> _reports = new();
    [ObservableProperty] private int _studentId;
    [ObservableProperty] private string _reportType = string.Empty;
    [ObservableProperty] private string _content = string.Empty;

    public StudentAcademicReportViewModel(IPrincipalService principalService, ISessionService sessionService, IDialogService dialogService)
    {
        _principalService = principalService;
        _sessionService = sessionService;
        _dialogService = dialogService;
    }

    [RelayCommand]
    private async Task LoadReportsAsync()
    {
        if (StudentId <= 0) return;
        SetBusy(true, "Loading reports...");
        var items = await _principalService.GetStudentReportsAsync(StudentId);
        Reports = new ObservableCollection<StudentReport>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task GenerateReportAsync()
    {
        if (StudentId <= 0 || string.IsNullOrWhiteSpace(ReportType))
        {
            _dialogService.ShowWarning("Student ID and Report Type are required.");
            return;
        }
        var report = new StudentReport
        {
            StudentId = StudentId,
            ReportType = ReportType,
            Content = Content,
            GeneratedByUserId = _sessionService.CurrentUser?.Id ?? 0
        };
        await _principalService.GenerateStudentReportAsync(report);
        await LoadReportsAsync();
        ReportType = string.Empty;
        Content = string.Empty;
    }
}
