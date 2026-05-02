using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class SchoolsViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private ObservableCollection<School> _schools = new();

    [ObservableProperty]
    private string _newName = string.Empty;

    [ObservableProperty]
    private string _newEmail = string.Empty;

    [ObservableProperty]
    private string _newPhone = string.Empty;

    [ObservableProperty]
    private string _newAddress = string.Empty;

    public SchoolsViewModel(ISuperAdminService superAdminService, IDialogService dialogService)
    {
        _superAdminService = superAdminService;
        _dialogService = dialogService;
        _ = LoadSchoolsAsync();
    }

    [RelayCommand]
    private async Task LoadSchoolsAsync()
    {
        SetBusy(true);
        var items = await _superAdminService.GetAllSchoolsAsync();
        Schools = new ObservableCollection<School>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task AddSchoolAsync()
    {
        if (string.IsNullOrWhiteSpace(NewName))
        {
            _dialogService.ShowWarning("School name is required.");
            return;
        }
        var school = new School
        {
            Name = NewName,
            ContactEmail = NewEmail,
            ContactPhone = NewPhone,
            Address = NewAddress
        };
        await _superAdminService.AddSchoolAsync(school);
        await LoadSchoolsAsync();
        NewName = string.Empty;
        NewEmail = string.Empty;
        NewPhone = string.Empty;
        NewAddress = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteSchoolAsync(School school)
    {
        if (_dialogService.ShowConfirm($"Delete school '{school.Name}'?"))
        {
            await _superAdminService.DeleteSchoolAsync(school.Id);
            await LoadSchoolsAsync();
        }
    }
}
