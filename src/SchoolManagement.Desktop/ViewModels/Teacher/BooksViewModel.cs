using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class BooksViewModel : BaseViewModel
{
    private readonly ITeacherService _teacherService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<Book> _books = new();
    [ObservableProperty] private string _newTitle = string.Empty;
    [ObservableProperty] private string _newAuthor = string.Empty;
    [ObservableProperty] private string _newIsbn = string.Empty;
    [ObservableProperty] private string _newPublisher = string.Empty;
    [ObservableProperty] private int _newTotalCopies = 1;
    [ObservableProperty] private int _newAvailableCopies = 1;

    public BooksViewModel(ITeacherService teacherService, ISessionService sessionService, IDialogService dialogService)
    {
        _teacherService = teacherService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadBooksAsync();
    }

    [RelayCommand]
    private async Task LoadBooksAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _teacherService.GetBooksAsync(schoolId);
        Books = new ObservableCollection<Book>(items);
    }

    [RelayCommand]
    private async Task AddBookAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            _dialogService.ShowWarning("Title is required.");
            return;
        }
        var book = new Book
        {
            Title = NewTitle,
            Author = NewAuthor,
            Isbn = NewIsbn,
            Publisher = NewPublisher,
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            TotalCopies = NewTotalCopies,
            AvailableCopies = NewAvailableCopies
        };
        await _teacherService.CreateBookAsync(book);
        await LoadBooksAsync();
        NewTitle = string.Empty;
        NewAuthor = string.Empty;
        NewIsbn = string.Empty;
        NewPublisher = string.Empty;
        NewTotalCopies = 1;
        NewAvailableCopies = 1;
    }

    [RelayCommand]
    private async Task DeleteBookAsync(Book book)
    {
        if (_dialogService.ShowConfirm($"Delete '{book.Title}'?"))
        {
            await _teacherService.DeleteBookAsync(book.Id);
            await LoadBooksAsync();
        }
    }
}
