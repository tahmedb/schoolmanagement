using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class SiteLinksViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private ObservableCollection<SiteLink> _links = new();

    [ObservableProperty]
    private SiteLink? _selectedLink;

    [ObservableProperty]
    private bool _isEditingLink;

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newUrl = string.Empty;

    public string SaveLinkActionText => IsEditingLink ? "Update Link" : "+ Add Link";

    partial void OnIsEditingLinkChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveLinkActionText));
    }

    public SiteLinksViewModel(ISuperAdminService superAdminService, IDialogService dialogService)
    {
        _superAdminService = superAdminService;
        _dialogService = dialogService;
        _ = LoadLinksAsync();
    }

    [RelayCommand]
    private async Task LoadLinksAsync()
    {
        SetBusy(true);
        var items = await _superAdminService.GetAllLinksAsync();
        Links = new ObservableCollection<SiteLink>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private void StartEditLink(SiteLink? link)
    {
        if (link == null)
            return;

        SelectedLink = link;
        NewTitle = link.Title;
        NewUrl = link.Url ?? string.Empty;
        IsEditingLink = true;
    }

    [RelayCommand]
    private void CancelEditLink()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveLinkAsync()
    {
        if (!ValidateRequired(NewTitle, "Title", _dialogService)
            || !ValidateRequired(NewUrl, "URL", _dialogService))
        {
            return;
        }

        if (IsEditingLink && SelectedLink != null)
        {
            SelectedLink.Title = NewTitle;
            SelectedLink.Url = NewUrl;
            await _superAdminService.UpdateLinkAsync(SelectedLink);
            _dialogService.ShowInfo("Link updated.");
        }
        else
        {
            await _superAdminService.CreateLinkAsync(new SiteLink { Title = NewTitle, Url = NewUrl });
            _dialogService.ShowInfo("Link added.");
        }

        await LoadLinksAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteLinkAsync(SiteLink link)
    {
        if (_dialogService.ShowConfirm($"Delete link '{link.Title}'?"))
        {
            await _superAdminService.DeleteLinkAsync(link.Id);
            await LoadLinksAsync();

            if (SelectedLink?.Id == link.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedLink = null;
        IsEditingLink = false;
        NewTitle = string.Empty;
        NewUrl = string.Empty;
    }
}
