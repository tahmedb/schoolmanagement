using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class BusDetailManageViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<BusDetail> _busDetails = new();
    [ObservableProperty] private string _newBusNumber = string.Empty;
    [ObservableProperty] private string _newBusModel = string.Empty;
    [ObservableProperty] private int _newCapacity;
    [ObservableProperty] private string _newDriverName = string.Empty;
    [ObservableProperty] private string _newDriverPhone = string.Empty;
    [ObservableProperty] private string _newRoute = string.Empty;

    public BusDetailManageViewModel(IPrincipalService principalService, ISessionService sessionService, IDialogService dialogService)
    {
        _principalService = principalService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadBusDetailsAsync();
    }

    [RelayCommand]
    private async Task LoadBusDetailsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _principalService.GetBusDetailsAsync(schoolId);
        BusDetails = new ObservableCollection<BusDetail>(items);
    }

    [RelayCommand]
    private async Task AddBusDetailAsync()
    {
        if (string.IsNullOrWhiteSpace(NewBusNumber))
        {
            _dialogService.ShowWarning("Bus number is required.");
            return;
        }
        var bus = new BusDetail
        {
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            BusNumber = NewBusNumber,
            BusModel = NewBusModel,
            Capacity = NewCapacity,
            DriverName = NewDriverName,
            DriverPhone = NewDriverPhone,
            Route = NewRoute
        };
        await _principalService.CreateBusDetailAsync(bus);
        await LoadBusDetailsAsync();
        NewBusNumber = string.Empty;
        NewBusModel = string.Empty;
        NewCapacity = 0;
        NewDriverName = string.Empty;
        NewDriverPhone = string.Empty;
        NewRoute = string.Empty;
    }

    [RelayCommand]
    private async Task DeleteBusDetailAsync(BusDetail bus)
    {
        if (_dialogService.ShowConfirm($"Delete bus '{bus.BusNumber}'?"))
        {
            await _principalService.DeleteBusDetailAsync(bus.Id);
            await LoadBusDetailsAsync();
        }
    }
}
