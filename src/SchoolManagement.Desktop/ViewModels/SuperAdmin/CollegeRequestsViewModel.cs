using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.SuperAdmin;

public partial class CollegeRequestsViewModel : BaseViewModel
{
    private readonly ISuperAdminService _superAdminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<CollegeRequest> _requests = new();

    [ObservableProperty]
    private string _newSchoolName = string.Empty;

    [ObservableProperty]
    private string _newContactPerson = string.Empty;

    [ObservableProperty]
    private string _newEmail = string.Empty;

    [ObservableProperty]
    private string _newPhone = string.Empty;

    [ObservableProperty]
    private string _newAddress = string.Empty;

    [ObservableProperty]
    private string _newNotes = string.Empty;

    [ObservableProperty]
    private bool _showPendingOnly = true;

    public CollegeRequestsViewModel(ISuperAdminService superAdminService, IDialogService dialogService, ISessionService sessionService)
    {
        _superAdminService = superAdminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadRequestsAsync();
    }

    [RelayCommand]
    private async Task LoadRequestsAsync()
    {
        SetBusy(true, "Loading requests...");
        IEnumerable<CollegeRequest> items;
        if (ShowPendingOnly)
            items = await _superAdminService.GetPendingRequestsAsync();
        else
            items = await _superAdminService.GetAllRequestsAsync();
        Requests = new ObservableCollection<CollegeRequest>(items);
        SetBusy(false);
    }

    partial void OnShowPendingOnlyChanged(bool value) => _ = LoadRequestsAsync();

    [RelayCommand]
    private async Task CreateRequestAsync()
    {
        if (string.IsNullOrWhiteSpace(NewSchoolName))
        {
            _dialogService.ShowWarning("School name is required.");
            return;
        }

        var request = new CollegeRequest
        {
            SchoolName = NewSchoolName,
            ContactPerson = NewContactPerson,
            Email = NewEmail,
            Phone = NewPhone,
            Address = NewAddress,
            Notes = NewNotes,
            Status = RequestStatus.Pending
        };

        await _superAdminService.CreateRequestAsync(request);
        _dialogService.ShowInfo("Request submitted successfully.");
        await LoadRequestsAsync();
        NewSchoolName = string.Empty;
        NewContactPerson = string.Empty;
        NewEmail = string.Empty;
        NewPhone = string.Empty;
        NewAddress = string.Empty;
        NewNotes = string.Empty;
    }

    [RelayCommand]
    private async Task ApproveRequestAsync(CollegeRequest request)
    {
        if (_dialogService.ShowConfirm($"Approve request from '{request.SchoolName}'?"))
        {
            var userId = _sessionService.CurrentUser?.Id ?? 0;
            await _superAdminService.ApproveRequestAsync(request.Id, userId);
            _dialogService.ShowInfo("Request approved and school created.");
            await LoadRequestsAsync();
        }
    }

    [RelayCommand]
    private async Task RejectRequestAsync(CollegeRequest request)
    {
        var reason = "Request declined by administrator.";
        if (_dialogService.ShowConfirm($"Reject request from '{request.SchoolName}'?"))
        {
            var userId = _sessionService.CurrentUser?.Id ?? 0;
            await _superAdminService.RejectRequestAsync(request.Id, userId, reason);
            await LoadRequestsAsync();
        }
    }
}
