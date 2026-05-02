using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class FeesDetailViewModel : BaseViewModel
{
    private readonly ITeacherService _teacherService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private ObservableCollection<Fee> _fees = new();
    [ObservableProperty] private int _filterStudentId;

    public FeesDetailViewModel(ITeacherService teacherService, ISessionService sessionService)
    {
        _teacherService = teacherService;
        _sessionService = sessionService;
        _ = LoadFeesAsync();
    }

    [RelayCommand]
    private async Task LoadFeesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading fees...");
        var items = await _teacherService.GetFeesAsync(schoolId, FilterStudentId > 0 ? FilterStudentId : null);
        Fees = new ObservableCollection<Fee>(items);
        SetBusy(false);
    }
}
