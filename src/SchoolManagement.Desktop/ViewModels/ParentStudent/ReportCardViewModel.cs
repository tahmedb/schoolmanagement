using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.ParentStudent;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.ParentStudent;

public partial class ReportCardViewModel : BaseViewModel
{
    private readonly IParentStudentService _parentStudentService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<ReportCard> _reportCards = new();

    public ReportCardViewModel(IParentStudentService parentStudentService, IDialogService dialogService, ISessionService sessionService)
    {
        _parentStudentService = parentStudentService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadReportCardsAsync();
    }

    [RelayCommand]
    private async Task LoadReportCardsAsync()
    {
        var studentId = await ResolveStudentIdAsync();
        if (studentId <= 0)
        {
            ReportCards = new ObservableCollection<ReportCard>();
            return;
        }

        SetBusy(true, "Loading report cards...");
        var items = await _parentStudentService.GetReportCardsAsync(studentId);
        ReportCards = new ObservableCollection<ReportCard>(items);
        SetBusy(false);
    }

    private async Task<int> ResolveStudentIdAsync()
    {
        var userId = _sessionService.CurrentUser?.Id ?? 0;
        if (userId == 0)
            return 0;

        if (_sessionService.CurrentRole == Role.Parent)
        {
            var students = await _parentStudentService.GetStudentsByParentUserIdAsync(userId);
            return students.FirstOrDefault()?.Id ?? 0;
        }

        var student = await _parentStudentService.GetStudentByUserIdAsync(userId);
        return student?.Id ?? 0;
    }
}
