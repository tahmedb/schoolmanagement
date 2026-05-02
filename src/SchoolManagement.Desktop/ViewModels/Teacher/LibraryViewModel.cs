using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class LibraryViewModel : BaseViewModel
{
    private readonly ITeacherService _teacherService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private string _libraryName = string.Empty;
    [ObservableProperty] private string _librarianName = string.Empty;
    [ObservableProperty] private string _contactPhone = string.Empty;
    [ObservableProperty] private string _location = string.Empty;
    [ObservableProperty] private string _openTime = string.Empty;
    [ObservableProperty] private string _closeTime = string.Empty;

    public LibraryViewModel(ITeacherService teacherService, ISessionService sessionService, IDialogService dialogService)
    {
        _teacherService = teacherService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadLibraryAsync();
    }

    [RelayCommand]
    private async Task LoadLibraryAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var lib = await _teacherService.GetLibraryAsync(schoolId);
        if (lib != null)
        {
            LibraryName = lib.LibraryName ?? string.Empty;
            LibrarianName = lib.LibrarianName ?? string.Empty;
            ContactPhone = lib.ContactPhone ?? string.Empty;
            Location = lib.Location ?? string.Empty;
            OpenTime = lib.OpenTime?.ToString(@"hh\:mm") ?? string.Empty;
            CloseTime = lib.CloseTime?.ToString(@"hh\:mm") ?? string.Empty;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        TimeSpan? open = null, close = null;
        if (TimeSpan.TryParse(OpenTime, out var o)) open = o;
        if (TimeSpan.TryParse(CloseTime, out var c)) close = c;

        var lib = new Library
        {
            SchoolId = schoolId,
            LibraryName = LibraryName,
            LibrarianName = LibrarianName,
            ContactPhone = ContactPhone,
            Location = Location,
            OpenTime = open,
            CloseTime = close
        };
        await _teacherService.SaveLibraryAsync(lib);
        _dialogService.ShowInfo("Library information saved.");
    }
}
