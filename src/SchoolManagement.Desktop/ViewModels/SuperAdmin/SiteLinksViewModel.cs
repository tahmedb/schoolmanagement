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
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newUrl = string.Empty;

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
    private async Task AddLinkAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            _dialogService.ShowWarning("Title is required.");
            return;
        }
        await _superAdminService.CreateLinkAsync(new SiteLink { Title = NewTitle, Url = NewUrl });
        await LoadLinksAsync();
        NewTitle = string.Empty;
        NewUrl = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteLinkAsync(SiteLink link)
    {
        if (_dialogService.ShowConfirm($"Delete link '{link.Title}'?"))
        {
            await _superAdminService.DeleteLinkAsync(link.Id);
            await LoadLinksAsync();
        }
    }
}
