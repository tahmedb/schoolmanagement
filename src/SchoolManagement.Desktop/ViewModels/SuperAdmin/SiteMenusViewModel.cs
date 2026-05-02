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
    private bool _isEditingMenu;

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newUrl = string.Empty;

    [ObservableProperty]
    private int _newDisplayOrder;

    public string SaveMenuActionText => IsEditingMenu ? "Update Menu" : "+ Add Menu";

    partial void OnIsEditingMenuChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveMenuActionText));
    }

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
    private void StartEditMenu(SiteMenu? menu)
    {
        if (menu == null)
            return;

        SelectedMenu = menu;
        NewTitle = menu.Title;
        NewUrl = menu.Url ?? string.Empty;
        NewDisplayOrder = menu.DisplayOrder;
        IsEditingMenu = true;
    }

    [RelayCommand]
    private void CancelEditMenu()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveMenuAsync()
    {
        if (!ValidateRequired(NewTitle, "Title", _dialogService))
            return;

        if (IsEditingMenu && SelectedMenu != null)
        {
            SelectedMenu.Title = NewTitle;
            SelectedMenu.Url = NewUrl;
            SelectedMenu.DisplayOrder = NewDisplayOrder;
            await _superAdminService.UpdateMenuAsync(SelectedMenu);
            _dialogService.ShowInfo("Menu updated.");
        }
        else
        {
            var menu = new SiteMenu
            {
                Title = NewTitle,
                Url = NewUrl,
                DisplayOrder = NewDisplayOrder
            };
            await _superAdminService.CreateMenuAsync(menu);
            _dialogService.ShowInfo("Menu added.");
        }

        await LoadMenusAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteMenuAsync(SiteMenu menu)
    {
        if (_dialogService.ShowConfirm($"Delete menu '{menu.Title}'?"))
        {
            await _superAdminService.DeleteMenuAsync(menu.Id);
            await LoadMenusAsync();

            if (SelectedMenu?.Id == menu.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedMenu = null;
        IsEditingMenu = false;
        NewTitle = string.Empty;
        NewUrl = string.Empty;
        NewDisplayOrder = 0;
    }
}
