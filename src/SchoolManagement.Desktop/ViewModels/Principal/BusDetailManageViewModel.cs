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
    [ObservableProperty] private BusDetail? _selectedBusDetail;
    [ObservableProperty] private bool _isEditingBusDetail;
    [ObservableProperty] private string _newBusNumber = string.Empty;
    [ObservableProperty] private string _newBusModel = string.Empty;
    [ObservableProperty] private int _newCapacity;
    [ObservableProperty] private string _newDriverName = string.Empty;
    [ObservableProperty] private string _newDriverPhone = string.Empty;
    [ObservableProperty] private string _newRoute = string.Empty;

    public string SaveBusActionText => IsEditingBusDetail ? "Update Bus" : "+ Add Bus";

    partial void OnIsEditingBusDetailChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveBusActionText));
    }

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
    private void StartEditBusDetail(BusDetail? bus)
    {
        if (bus == null)
            return;

        SelectedBusDetail = bus;
        NewBusNumber = bus.BusNumber;
        NewBusModel = bus.BusModel ?? string.Empty;
        NewCapacity = bus.Capacity;
        NewDriverName = bus.DriverName ?? string.Empty;
        NewDriverPhone = bus.DriverPhone ?? string.Empty;
        NewRoute = bus.Route ?? string.Empty;
        IsEditingBusDetail = true;
    }

    [RelayCommand]
    private void CancelEditBusDetail()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveBusDetailAsync()
    {
        if (!ValidateRequired(NewBusNumber, "Bus number", _dialogService)
            || !ValidatePositive(NewCapacity, "Capacity", _dialogService)
            || !ValidatePhone(NewDriverPhone, "Driver phone", _dialogService))
        {
            return;
        }

        if (IsEditingBusDetail && SelectedBusDetail != null)
        {
            SelectedBusDetail.BusNumber = NewBusNumber;
            SelectedBusDetail.BusModel = NewBusModel;
            SelectedBusDetail.Capacity = NewCapacity;
            SelectedBusDetail.DriverName = NewDriverName;
            SelectedBusDetail.DriverPhone = NewDriverPhone;
            SelectedBusDetail.Route = NewRoute;

            await _principalService.UpdateBusDetailAsync(SelectedBusDetail);
            _dialogService.ShowInfo("Bus detail updated.");
        }
        else
        {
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
            _dialogService.ShowInfo("Bus added.");
        }

        await LoadBusDetailsAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteBusDetailAsync(BusDetail bus)
    {
        if (_dialogService.ShowConfirm($"Delete bus '{bus.BusNumber}'?"))
        {
            await _principalService.DeleteBusDetailAsync(bus.Id);
            await LoadBusDetailsAsync();

            if (SelectedBusDetail?.Id == bus.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedBusDetail = null;
        IsEditingBusDetail = false;
        NewBusNumber = string.Empty;
        NewBusModel = string.Empty;
        NewCapacity = 0;
        NewDriverName = string.Empty;
        NewDriverPhone = string.Empty;
        NewRoute = string.Empty;
    }
}
