using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.ParentStudent;

public partial class LibraryDetailViewModel : BaseViewModel
{
    private readonly IParentStudentService _parentStudentService;
    private readonly ISessionService _sessionService;

    [ObservableProperty] private string _libraryName = string.Empty;
    [ObservableProperty] private string _librarianName = string.Empty;
    [ObservableProperty] private string _contactPhone = string.Empty;
    [ObservableProperty] private string _location = string.Empty;
    [ObservableProperty] private string _openTime = string.Empty;
    [ObservableProperty] private string _closeTime = string.Empty;

    public LibraryDetailViewModel(IParentStudentService parentStudentService, ISessionService sessionService)
    {
        _parentStudentService = parentStudentService;
        _sessionService = sessionService;
        _ = LoadLibraryAsync();
    }

    [RelayCommand]
    private async Task LoadLibraryAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var lib = await _parentStudentService.GetLibraryAsync(schoolId);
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
}
