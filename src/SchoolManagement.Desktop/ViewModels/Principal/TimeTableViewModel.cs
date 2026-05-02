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
    private TimeTable? _selectedEntry;

    [ObservableProperty]
    private bool _isEditingEntry;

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

    public string SaveEntryActionText => IsEditingEntry ? "Update" : "+ Add";

    partial void OnIsEditingEntryChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveEntryActionText));
    }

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
    private void StartEditEntry(TimeTable? entry)
    {
        if (entry == null)
            return;

        SelectedEntry = entry;
        NewDayOfWeek = entry.DayOfWeek;
        NewStartTime = entry.StartTime;
        NewEndTime = entry.EndTime;
        NewSubjectId = entry.SubjectId ?? 0;
        NewRoomNumber = entry.RoomNumber ?? string.Empty;
        IsEditingEntry = true;
    }

    [RelayCommand]
    private void CancelEditEntry()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveEntryAsync()
    {
        if (SelectedClass == null)
        {
            _dialogService.ShowWarning("Class is required.");
            return;
        }

        if (!ValidateRequired(NewDayOfWeek, "Day", _dialogService))
            return;

        if (NewSubjectId <= 0)
        {
            _dialogService.ShowWarning("Subject is required.");
            return;
        }

        if (NewStartTime >= NewEndTime)
        {
            _dialogService.ShowWarning("Start time must be earlier than end time.");
            return;
        }

        if (IsEditingEntry && SelectedEntry != null)
        {
            SelectedEntry.ClassId = SelectedClass.Id;
            SelectedEntry.SubjectId = NewSubjectId;
            SelectedEntry.DayOfWeek = NewDayOfWeek;
            SelectedEntry.StartTime = NewStartTime;
            SelectedEntry.EndTime = NewEndTime;
            SelectedEntry.RoomNumber = NewRoomNumber;

            await _principalService.UpdateTimeTableEntryAsync(SelectedEntry);
            _dialogService.ShowInfo("Entry updated.");
        }
        else
        {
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
        }

        await LoadTimeTableAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteEntryAsync(TimeTable entry)
    {
        if (_dialogService.ShowConfirm("Delete this timetable entry?"))
        {
            await _principalService.DeleteTimeTableEntryAsync(entry.Id);
            await LoadTimeTableAsync();

            if (SelectedEntry?.Id == entry.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedEntry = null;
        IsEditingEntry = false;
        NewDayOfWeek = "Monday";
        NewStartTime = new TimeSpan(8, 0, 0);
        NewEndTime = new TimeSpan(9, 0, 0);
        NewSubjectId = 0;
        NewRoomNumber = string.Empty;
    }
}
