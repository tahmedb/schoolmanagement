using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class StudentDetailViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private ObservableCollection<Student> _students = new();
    [ObservableProperty] private string _searchText = string.Empty;

    public StudentDetailViewModel(IPrincipalService principalService, ISessionService sessionService)
    {
        _principalService = principalService;
        _sessionService = sessionService;
        _ = LoadStudentsAsync();
    }

    [RelayCommand]
    private async Task LoadStudentsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading students...");
        var items = await _principalService.GetStudentDetailsAsync(schoolId);
        Students = new ObservableCollection<Student>(items);
        SetBusy(false);
    }
}
