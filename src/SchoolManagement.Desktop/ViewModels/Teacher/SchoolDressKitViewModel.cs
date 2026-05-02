using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class SchoolDressKitViewModel : BaseViewModel
{
    private readonly ITeacherService _teacherService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<SchoolDressKit> _kits = new();
    [ObservableProperty] private SchoolDressKit? _selectedKit;
    [ObservableProperty] private bool _isEditingKit;
    [ObservableProperty] private string _newKitName = string.Empty;
    [ObservableProperty] private string _newDescription = string.Empty;
    [ObservableProperty] private decimal _newPrice;
    [ObservableProperty] private string _newSizeOptions = string.Empty;

    public string SaveKitActionText => IsEditingKit ? "Update Kit" : "+ Add Kit";

    partial void OnIsEditingKitChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveKitActionText));
    }

    public SchoolDressKitViewModel(ITeacherService teacherService, ISessionService sessionService, IDialogService dialogService)
    {
        _teacherService = teacherService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadKitsAsync();
    }

    [RelayCommand]
    private async Task LoadKitsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _teacherService.GetSchoolDressKitsAsync(schoolId);
        Kits = new ObservableCollection<SchoolDressKit>(items);
    }

    [RelayCommand]
    private void StartEditKit(SchoolDressKit? kit)
    {
        if (kit == null)
            return;

        SelectedKit = kit;
        NewKitName = kit.KitName;
        NewDescription = kit.Description ?? string.Empty;
        NewPrice = kit.Price;
        NewSizeOptions = kit.SizeOptions ?? string.Empty;
        IsEditingKit = true;
    }

    [RelayCommand]
    private void CancelEditKit()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveKitAsync()
    {
        if (!ValidateRequired(NewKitName, "Kit name", _dialogService))
            return;

        if (NewPrice < 0)
        {
            _dialogService.ShowWarning("Price cannot be negative.");
            return;
        }

        if (IsEditingKit && SelectedKit != null)
        {
            SelectedKit.KitName = NewKitName;
            SelectedKit.Description = NewDescription;
            SelectedKit.Price = NewPrice;
            SelectedKit.SizeOptions = NewSizeOptions;

            await _teacherService.UpdateSchoolDressKitAsync(SelectedKit);
            _dialogService.ShowInfo("Dress kit updated.");
        }
        else
        {
            var kit = new SchoolDressKit
            {
                SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
                KitName = NewKitName,
                Description = NewDescription,
                Price = NewPrice,
                SizeOptions = NewSizeOptions
            };

            await _teacherService.CreateSchoolDressKitAsync(kit);
            _dialogService.ShowInfo("Dress kit added.");
        }

        await LoadKitsAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteKitAsync(SchoolDressKit kit)
    {
        if (_dialogService.ShowConfirm($"Delete '{kit.KitName}'?"))
        {
            await _teacherService.DeleteSchoolDressKitAsync(kit.Id);
            await LoadKitsAsync();

            if (SelectedKit?.Id == kit.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedKit = null;
        IsEditingKit = false;
        NewKitName = string.Empty;
        NewDescription = string.Empty;
        NewPrice = 0;
        NewSizeOptions = string.Empty;
    }
}
