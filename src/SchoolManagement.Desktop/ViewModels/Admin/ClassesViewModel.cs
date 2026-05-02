using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Admin;

public partial class ClassesViewModel : BaseViewModel
{
    private readonly IAdminService _adminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Class> _classes = new();

    [ObservableProperty]
    private string _newClassName = string.Empty;

    [ObservableProperty]
    private string _newSection = string.Empty;

    public ClassesViewModel(IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
    {
        _adminService = adminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadClassesAsync();
    }

    [RelayCommand]
    private async Task LoadClassesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading classes...");
        var items = await _adminService.GetClassesAsync(schoolId);
        Classes = new ObservableCollection<Class>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task AddClassAsync()
    {
        if (string.IsNullOrWhiteSpace(NewClassName))
        {
            _dialogService.ShowWarning("Class name is required.");
            return;
        }

        var cls = new Class
        {
            ClassName = NewClassName,
            Section = NewSection,
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            IsActive = true
        };

        await _adminService.CreateClassAsync(cls);
        await LoadClassesAsync();
        NewClassName = string.Empty;
        NewSection = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteClassAsync(Class cls)
    {
        if (_dialogService.ShowConfirm($"Delete class '{cls.ClassName}'?"))
        {
            await _adminService.DeleteClassAsync(cls.Id);
            await LoadClassesAsync();
        }
    }
}
