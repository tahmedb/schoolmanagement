using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class SiteMenusViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private ObservableCollection<SiteMenu> _menus = new();

    [ObservableProperty]
    private SiteMenu? _selectedMenu;

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newUrl = string.Empty;

    [ObservableProperty]
    private int _newDisplayOrder;

    public SiteMenusViewModel(ISuperAdminService superAdminService, IDialogService dialogService)
    {
        _superAdminService = superAdminService;
        _dialogService = dialogService;
        _ = LoadMenusAsync();
    }

    [RelayCommand]
    private async Task LoadMenusAsync()
    {
        SetBusy(true);
        var items = await _superAdminService.GetAllMenusAsync();
        Menus = new ObservableCollection<SiteMenu>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task AddMenuAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            _dialogService.ShowWarning("Title is required.");
            return;
        }
        var menu = new SiteMenu
        {
            Title = NewTitle,
            Url = NewUrl,
            DisplayOrder = NewDisplayOrder
        };
        await _superAdminService.CreateMenuAsync(menu);
        await LoadMenusAsync();
        NewTitle = string.Empty;
        NewUrl = string.Empty;
        NewDisplayOrder = 0;
    }

    [RelayCommand]
    private async Task DeleteMenuAsync(SiteMenu menu)
    {
        if (_dialogService.ShowConfirm($"Delete menu '{menu.Title}'?"))
        {
            await _superAdminService.DeleteMenuAsync(menu.Id);
            await LoadMenusAsync();
        }
    }
}
