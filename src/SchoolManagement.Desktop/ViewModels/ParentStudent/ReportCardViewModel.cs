using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.ParentStudent;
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
        var userId = _sessionService.CurrentUser?.Id ?? 0;
        SetBusy(true, "Loading report cards...");
        var items = await _parentStudentService.GetReportCardsAsync(userId);
        ReportCards = new ObservableCollection<ReportCard>(items);
        SetBusy(false);
    }
}
