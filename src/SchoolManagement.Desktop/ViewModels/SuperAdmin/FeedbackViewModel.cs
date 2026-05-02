using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Messaging;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class FeedbackViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Feedback> _feedbackList = new();

    [ObservableProperty]
    private Feedback? _selectedFeedback;

    [ObservableProperty]
    private string _resolutionNotes = string.Empty;

    public FeedbackViewModel(ISuperAdminService superAdminService, IDialogService dialogService, ISessionService sessionService)
    {
        _superAdminService = superAdminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadFeedbackAsync();
    }

    [RelayCommand]
    private async Task LoadFeedbackAsync()
    {
        SetBusy(true, "Loading feedback...");
        var items = await _superAdminService.GetFeedbackAsync();
        FeedbackList = new ObservableCollection<Feedback>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task ResolveFeedbackAsync(Feedback feedback)
    {
        if (feedback.IsResolved)
        {
            _dialogService.ShowInfo("This feedback is already resolved.");
            return;
        }

        var userId = _sessionService.CurrentUser?.Id ?? 0;
        await _superAdminService.ResolveFeedbackAsync(feedback.Id, userId, ResolutionNotes);
        _dialogService.ShowInfo("Feedback resolved.");
        ResolutionNotes = string.Empty;
        await LoadFeedbackAsync();
    }
}
