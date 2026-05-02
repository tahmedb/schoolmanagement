using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class TimeTableViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly IAdminService _adminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<Class> _classes = new();

    [ObservableProperty]
    private Class? _selectedClass;

    [ObservableProperty]
    private ObservableCollection<TimeTable> _entries = new();

    [ObservableProperty]
    private string _newDayOfWeek = "Monday";

    [ObservableProperty]
    private TimeSpan _newStartTime = new(8, 0, 0);

    [ObservableProperty]
    private TimeSpan _newEndTime = new(9, 0, 0);

    [ObservableProperty]
    private int _newSubjectId;

    [ObservableProperty]
    private string _newRoomNumber = string.Empty;

    [ObservableProperty]
    private ObservableCollection<Subject> _subjects = new();

    public TimeTableViewModel(IPrincipalService principalService, IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
    {
        _principalService = principalService;
        _adminService = adminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        Classes = new ObservableCollection<Class>(await _adminService.GetClassesAsync(schoolId));
        Subjects = new ObservableCollection<Subject>(await _adminService.GetSubjectsAsync(schoolId));
    }

    partial void OnSelectedClassChanged(Class? value)
    {
        if (value != null)
            _ = LoadTimeTableAsync();
    }

    [RelayCommand]
    private async Task LoadTimeTableAsync()
    {
        if (SelectedClass == null) return;
        SetBusy(true, "Loading timetable...");
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _principalService.GetTimeTableAsync(schoolId, SelectedClass.Id);
        Entries = new ObservableCollection<TimeTable>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task AddEntryAsync()
    {
        if (SelectedClass == null) return;

        var entry = new TimeTable
        {
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            ClassId = SelectedClass.Id,
            SubjectId = NewSubjectId,
            DayOfWeek = NewDayOfWeek,
            StartTime = NewStartTime,
            EndTime = NewEndTime,
            RoomNumber = NewRoomNumber
        };

        await _principalService.CreateTimeTableEntryAsync(entry);
        _dialogService.ShowInfo("Entry added.");
        await LoadTimeTableAsync();
    }

    [RelayCommand]
    private async Task DeleteEntryAsync(TimeTable entry)
    {
        if (_dialogService.ShowConfirm("Delete this timetable entry?"))
        {
            await _principalService.DeleteTimeTableEntryAsync(entry.Id);
            await LoadTimeTableAsync();
        }
    }
}
