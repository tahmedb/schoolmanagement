using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class QuotaViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<School> _schools = new();

    [ObservableProperty]
    private School? _selectedSchool;

    [ObservableProperty]
    private int _maxUsers;

    [ObservableProperty]
    private int _maxStorageGb;

    [ObservableProperty]
    private int _maxAdmins;

    [ObservableProperty]
    private int _maxTeachers;

    [ObservableProperty]
    private int _maxStudents;

    [ObservableProperty]
    private ObservableCollection<Quota> _quotas = new();

    public QuotaViewModel(ISuperAdminService superAdminService, IDialogService dialogService, ISessionService sessionService)
    {
        _superAdminService = superAdminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        SetBusy(true, "Loading...");
        Schools = new ObservableCollection<School>(await _superAdminService.GetAllSchoolsAsync());
        Quotas = new ObservableCollection<Quota>(await _superAdminService.GetAllQuotasAsync());
        SetBusy(false);
    }

    partial void OnSelectedSchoolChanged(School? value)
    {
        if (value != null)
            _ = LoadQuotaForSchoolAsync();
    }

    private async Task LoadQuotaForSchoolAsync()
    {
        if (SelectedSchool == null) return;
        try
        {
            var quota = await _superAdminService.GetQuotaBySchoolAsync(SelectedSchool.Id);
            MaxUsers = quota.MaxUsers;
            MaxStorageGb = quota.MaxStorageGb;
            MaxAdmins = quota.MaxAdmins;
            MaxTeachers = quota.MaxTeachers;
            MaxStudents = quota.MaxStudents;
        }
        catch
        {
            MaxUsers = 100;
            MaxStorageGb = 10;
            MaxAdmins = 5;
            MaxTeachers = 20;
            MaxStudents = 200;
        }
    }

    [RelayCommand]
    private async Task SaveQuotaAsync()
    {
        if (SelectedSchool == null) return;

        var quota = new Quota
        {
            SchoolId = SelectedSchool.Id,
            MaxUsers = MaxUsers,
            MaxStorageGb = MaxStorageGb,
            MaxAdmins = MaxAdmins,
            MaxTeachers = MaxTeachers,
            MaxStudents = MaxStudents,
            DefinedByUserId = _sessionService.CurrentUser?.Id ?? 0
        };

        await _superAdminService.SetQuotaAsync(quota);
        _dialogService.ShowInfo("Quota saved successfully.");
        await LoadAsync();
    }
}
