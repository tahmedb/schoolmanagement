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
    private School? _selectedSchool;

    [ObservableProperty]
    private bool _isEditingSchool;

    [ObservableProperty]
    private string _newName = string.Empty;

    [ObservableProperty]
    private string _newEmail = string.Empty;

    [ObservableProperty]
    private string _newPhone = string.Empty;

    [ObservableProperty]
    private string _newAddress = string.Empty;

    public string SaveSchoolActionText => IsEditingSchool ? "Update School" : "+ Add School";

    partial void OnIsEditingSchoolChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveSchoolActionText));
    }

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
    private void StartEditSchool(School? school)
    {
        if (school == null)
            return;

        SelectedSchool = school;
        NewName = school.Name;
        NewEmail = school.ContactEmail ?? string.Empty;
        NewPhone = school.ContactPhone ?? string.Empty;
        NewAddress = school.Address ?? string.Empty;
        IsEditingSchool = true;
    }

    [RelayCommand]
    private void CancelEditSchool()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveSchoolAsync()
    {
        if (!ValidateRequired(NewName, "School name", _dialogService)
            || !ValidatePhone(NewPhone, "Phone", _dialogService))
        {
            return;
        }

        if (IsEditingSchool && SelectedSchool != null)
        {
            SelectedSchool.Name = NewName;
            SelectedSchool.ContactEmail = NewEmail;
            SelectedSchool.ContactPhone = NewPhone;
            SelectedSchool.Address = NewAddress;

            await _superAdminService.UpdateSchoolAsync(SelectedSchool);
            _dialogService.ShowInfo("School updated.");
        }
        else
        {
            var school = new School
            {
                Name = NewName,
                ContactEmail = NewEmail,
                ContactPhone = NewPhone,
                Address = NewAddress
            };

            await _superAdminService.AddSchoolAsync(school);
            _dialogService.ShowInfo("School added.");
        }

        await LoadSchoolsAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteSchoolAsync(School school)
    {
        if (_dialogService.ShowConfirm($"Delete school '{school.Name}'?"))
        {
            await _superAdminService.DeleteSchoolAsync(school.Id);
            await LoadSchoolsAsync();

            if (SelectedSchool?.Id == school.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedSchool = null;
        IsEditingSchool = false;
        NewName = string.Empty;
        NewEmail = string.Empty;
        NewPhone = string.Empty;
        NewAddress = string.Empty;
    }
}
