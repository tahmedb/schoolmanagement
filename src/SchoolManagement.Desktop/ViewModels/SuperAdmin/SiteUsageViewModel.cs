using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class SiteUsageViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private ObservableCollection<SiteUsage> _usageRecords = new();

    [ObservableProperty]
    private DateTime _fromDate = DateTime.Today.AddDays(-30);

    [ObservableProperty]
    private DateTime _toDate = DateTime.Today;

    [ObservableProperty]
    private int _totalVisits;

    [ObservableProperty]
    private int _totalUniqueUsers;

    public SiteUsageViewModel(ISuperAdminService superAdminService, IDialogService dialogService)
    {
        _superAdminService = superAdminService;
        _dialogService = dialogService;
        _ = LoadUsageAsync();
    }

    [RelayCommand]
    private async Task LoadUsageAsync()
    {
        SetBusy(true, "Loading usage data...");
        var items = await _superAdminService.GetSiteUsageAsync(FromDate, ToDate.AddDays(1));
        UsageRecords = new ObservableCollection<SiteUsage>(items);
        TotalVisits = items.Sum(u => u.PageVisits);
        TotalUniqueUsers = items.Sum(u => u.UniqueUsers);
        SetBusy(false);
    }
}
