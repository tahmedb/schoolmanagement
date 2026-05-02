using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class NoticesViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Notice> _notices = new();

    [ObservableProperty]
    private Notice? _selectedNotice;

    [ObservableProperty]
    private bool _isEditingNotice;

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newContent = string.Empty;

    [ObservableProperty]
    private string _newTargetRole = string.Empty;

    public string SaveNoticeActionText => IsEditingNotice ? "Update Notice" : "+ Publish Notice";

    partial void OnIsEditingNoticeChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveNoticeActionText));
    }

    public NoticesViewModel(IPrincipalService principalService, IDialogService dialogService, ISessionService sessionService)
    {
        _principalService = principalService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadNoticesAsync();
    }

    [RelayCommand]
    private async Task LoadNoticesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading notices...");
        var items = await _principalService.GetNoticesAsync(schoolId);
        Notices = new ObservableCollection<Notice>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private void StartEditNotice(Notice? notice)
    {
        if (notice == null)
            return;

        SelectedNotice = notice;
        NewTitle = notice.Title;
        NewContent = notice.Content ?? string.Empty;
        NewTargetRole = notice.TargetRole ?? string.Empty;
        IsEditingNotice = true;
    }

    [RelayCommand]
    private void CancelEditNotice()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveNoticeAsync()
    {
        if (!ValidateRequired(NewTitle, "Title", _dialogService)
            || !ValidateRequired(NewContent, "Content", _dialogService))
        {
            return;
        }

        if (IsEditingNotice && SelectedNotice != null)
        {
            SelectedNotice.Title = NewTitle;
            SelectedNotice.Content = NewContent;
            SelectedNotice.TargetRole = string.IsNullOrWhiteSpace(NewTargetRole) ? null : NewTargetRole;

            await _principalService.UpdateNoticeAsync(SelectedNotice);
            _dialogService.ShowInfo("Notice updated.");
        }
        else
        {
            var notice = new Notice
            {
                Title = NewTitle,
                Content = NewContent,
                TargetRole = string.IsNullOrWhiteSpace(NewTargetRole) ? null : NewTargetRole,
                SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
                PostedByUserId = _sessionService.CurrentUser?.Id ?? 0
            };

            await _principalService.CreateNoticeAsync(notice);
            _dialogService.ShowInfo("Notice published.");
        }

        await LoadNoticesAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteNoticeAsync(Notice notice)
    {
        if (_dialogService.ShowConfirm($"Delete notice '{notice.Title}'?"))
        {
            await _principalService.DeleteNoticeAsync(notice.Id);
            await LoadNoticesAsync();

            if (SelectedNotice?.Id == notice.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedNotice = null;
        IsEditingNotice = false;
        NewTitle = string.Empty;
        NewContent = string.Empty;
        NewTargetRole = string.Empty;
    }
}
