using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Admin;

public partial class NewsViewModel : BaseViewModel
{
    private readonly IAdminService _adminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<News> _newsList = new();

    [ObservableProperty]
    private News? _selectedNews;

    [ObservableProperty]
    private bool _isEditingNews;

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newContent = string.Empty;

    public string SaveNewsActionText => IsEditingNews ? "Update News" : "+ Publish News";

    partial void OnIsEditingNewsChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveNewsActionText));
    }

    public NewsViewModel(IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
    {
        _adminService = adminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadNewsAsync();
    }

    [RelayCommand]
    private async Task LoadNewsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading news...");
        var items = await _adminService.GetNewsAsync(schoolId);
        NewsList = new ObservableCollection<News>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private void StartEditNews(News? news)
    {
        if (news == null)
            return;

        SelectedNews = news;
        NewTitle = news.Title;
        NewContent = news.Content ?? string.Empty;
        IsEditingNews = true;
    }

    [RelayCommand]
    private void CancelEditNews()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveNewsAsync()
    {
        if (!ValidateRequired(NewTitle, "Title", _dialogService)
            || !ValidateRequired(NewContent, "Content", _dialogService))
        {
            return;
        }

        if (IsEditingNews && SelectedNews != null)
        {
            SelectedNews.Title = NewTitle;
            SelectedNews.Content = NewContent;

            await _adminService.UpdateNewsAsync(SelectedNews);
            _dialogService.ShowInfo("News updated.");
        }
        else
        {
            var news = new News
            {
                Title = NewTitle,
                Content = NewContent,
                SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
                CreatedByUserId = _sessionService.CurrentUser?.Id ?? 0,
                IsPublished = true
            };

            await _adminService.CreateNewsAsync(news);
            _dialogService.ShowInfo("News published.");
        }

        await LoadNewsAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteNewsAsync(News news)
    {
        if (_dialogService.ShowConfirm($"Delete news '{news.Title}'?"))
        {
            await _adminService.DeleteNewsAsync(news.Id);
            await LoadNewsAsync();

            if (SelectedNews?.Id == news.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedNews = null;
        IsEditingNews = false;
        NewTitle = string.Empty;
        NewContent = string.Empty;
    }
}
