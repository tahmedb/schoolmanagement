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
    [ObservableProperty] private string _newKitName = string.Empty;
    [ObservableProperty] private string _newDescription = string.Empty;
    [ObservableProperty] private decimal _newPrice;
    [ObservableProperty] private string _newSizeOptions = string.Empty;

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
    private async Task AddKitAsync()
    {
        if (string.IsNullOrWhiteSpace(NewKitName))
        {
            _dialogService.ShowWarning("Kit name is required.");
            return;
        }
        var kit = new SchoolDressKit
        {
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            KitName = NewKitName,
            Description = NewDescription,
            Price = NewPrice,
            SizeOptions = NewSizeOptions
        };
        await _teacherService.CreateSchoolDressKitAsync(kit);
        await LoadKitsAsync();
        NewKitName = string.Empty;
        NewDescription = string.Empty;
        NewPrice = 0;
        NewSizeOptions = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteKitAsync(SchoolDressKit kit)
    {
        if (_dialogService.ShowConfirm($"Delete '{kit.KitName}'?"))
        {
            await _teacherService.DeleteSchoolDressKitAsync(kit.Id);
            await LoadKitsAsync();
        }
    }
}
