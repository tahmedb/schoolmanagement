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
    private Class? _selectedClass;

    [ObservableProperty]
    private bool _isEditingClass;

    [ObservableProperty]
    private string _newClassName = string.Empty;

    [ObservableProperty]
    private string _newSection = string.Empty;

    public string SaveClassActionText => IsEditingClass ? "Update Class" : "+ Add Class";

    partial void OnIsEditingClassChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveClassActionText));
    }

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
    private void StartEditClass(Class? cls)
    {
        if (cls == null)
            return;

        SelectedClass = cls;
        NewClassName = cls.ClassName;
        NewSection = cls.Section ?? string.Empty;
        IsEditingClass = true;
    }

    [RelayCommand]
    private void CancelEditClass()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveClassAsync()
    {
        if (!ValidateRequired(NewClassName, "Class name", _dialogService))
            return;

        if (IsEditingClass && SelectedClass != null)
        {
            SelectedClass.ClassName = NewClassName;
            SelectedClass.Section = NewSection;
            await _adminService.UpdateClassAsync(SelectedClass);
            _dialogService.ShowInfo("Class updated.");
        }
        else
        {
            var cls = new Class
            {
                ClassName = NewClassName,
                Section = NewSection,
                SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
                IsActive = true
            };

            await _adminService.CreateClassAsync(cls);
            _dialogService.ShowInfo("Class added.");
        }

        await LoadClassesAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteClassAsync(Class cls)
    {
        if (_dialogService.ShowConfirm($"Delete class '{cls.ClassName}'?"))
        {
            await _adminService.DeleteClassAsync(cls.Id);
            await LoadClassesAsync();

            if (SelectedClass?.Id == cls.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedClass = null;
        IsEditingClass = false;
        NewClassName = string.Empty;
        NewSection = string.Empty;
    }
}
