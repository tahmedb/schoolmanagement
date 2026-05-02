using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.ParentStudent;

public partial class FeesStructureViewModel : BaseViewModel
{
    private readonly IParentStudentService _parentStudentService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private ObservableCollection<Fee> _fees = new();

    public FeesStructureViewModel(IParentStudentService parentStudentService, ISessionService sessionService)
    {
        _parentStudentService = parentStudentService;
        _sessionService = sessionService;
        _ = LoadFeesAsync();
    }

    [RelayCommand]
    private async Task LoadFeesAsync()
    {
        var studentId = await ResolveStudentIdAsync();
        if (studentId <= 0)
        {
            Fees = new ObservableCollection<Fee>();
            return;
        }

        SetBusy(true, "Loading fee structure...");
        var items = await _parentStudentService.GetFeesAsync(studentId);
        Fees = new ObservableCollection<Fee>(items);
        SetBusy(false);
    }

    private async Task<int> ResolveStudentIdAsync()
    {
        var userId = _sessionService.CurrentUser?.Id ?? 0;
        if (userId == 0)
            return 0;

        if (_sessionService.CurrentRole == Role.Parent)
        {
            var students = await _parentStudentService.GetStudentsByParentUserIdAsync(userId);
            return students.FirstOrDefault()?.Id ?? 0;
        }

        var student = await _parentStudentService.GetStudentByUserIdAsync(userId);
        return student?.Id ?? 0;
    }
}
