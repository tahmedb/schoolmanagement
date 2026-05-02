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
    [ObservableProperty] private Book? _selectedBook;
    [ObservableProperty] private bool _isEditingBook;
    [ObservableProperty] private string _newTitle = string.Empty;
    [ObservableProperty] private string _newAuthor = string.Empty;
    [ObservableProperty] private string _newIsbn = string.Empty;
    [ObservableProperty] private string _newPublisher = string.Empty;
    [ObservableProperty] private int _newTotalCopies = 1;
    [ObservableProperty] private int _newAvailableCopies = 1;

    public string SaveBookActionText => IsEditingBook ? "Update Book" : "+ Add Book";

    partial void OnIsEditingBookChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveBookActionText));
    }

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
    private void StartEditBook(Book? book)
    {
        if (book == null)
            return;

        SelectedBook = book;
        NewTitle = book.Title;
        NewAuthor = book.Author ?? string.Empty;
        NewIsbn = book.Isbn ?? string.Empty;
        NewPublisher = book.Publisher ?? string.Empty;
        NewTotalCopies = book.TotalCopies;
        NewAvailableCopies = book.AvailableCopies;
        IsEditingBook = true;
    }

    [RelayCommand]
    private void CancelEditBook()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveBookAsync()
    {
        if (!ValidateRequired(NewTitle, "Title", _dialogService)
            || !ValidatePositive(NewTotalCopies, "Total copies", _dialogService)
            || !ValidatePositive(NewAvailableCopies, "Available copies", _dialogService))
        {
            return;
        }

        if (NewAvailableCopies > NewTotalCopies)
        {
            _dialogService.ShowWarning("Available copies cannot exceed total copies.");
            return;
        }

        if (IsEditingBook && SelectedBook != null)
        {
            SelectedBook.Title = NewTitle;
            SelectedBook.Author = NewAuthor;
            SelectedBook.Isbn = NewIsbn;
            SelectedBook.Publisher = NewPublisher;
            SelectedBook.TotalCopies = NewTotalCopies;
            SelectedBook.AvailableCopies = NewAvailableCopies;

            await _teacherService.UpdateBookAsync(SelectedBook);
            _dialogService.ShowInfo("Book updated.");
        }
        else
        {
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
            _dialogService.ShowInfo("Book added.");
        }

        await LoadBooksAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteBookAsync(Book book)
    {
        if (_dialogService.ShowConfirm($"Delete '{book.Title}'?"))
        {
            await _teacherService.DeleteBookAsync(book.Id);
            await LoadBooksAsync();

            if (SelectedBook?.Id == book.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedBook = null;
        IsEditingBook = false;
        NewTitle = string.Empty;
        NewAuthor = string.Empty;
        NewIsbn = string.Empty;
        NewPublisher = string.Empty;
        NewTotalCopies = 1;
        NewAvailableCopies = 1;
    }
}
