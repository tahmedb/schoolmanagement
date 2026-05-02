using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class TutorialNotesViewModel : BaseViewModel
{
    private readonly ITeacherService _teacherService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;
    private readonly IAdminService _adminService;

    [ObservableProperty] private ObservableCollection<TutorialNote> _notes = new();
    [ObservableProperty] private ObservableCollection<Class> _classes = new();
    [ObservableProperty] private ObservableCollection<Subject> _subjects = new();
    [ObservableProperty] private Class? _selectedClass;
    [ObservableProperty] private Subject? _selectedSubject;
    [ObservableProperty] private TutorialNote? _selectedNote;
    [ObservableProperty] private bool _isEditingNote;
    [ObservableProperty] private string _newTitle = string.Empty;
    [ObservableProperty] private string _newContent = string.Empty;

    public string SaveNoteActionText => IsEditingNote ? "Update Note" : "+ Add Note";

    partial void OnIsEditingNoteChanged(bool value)
    {
        OnPropertyChanged(nameof(SaveNoteActionText));
    }

    public TutorialNotesViewModel(ITeacherService teacherService, ISessionService sessionService, IDialogService dialogService, IAdminService adminService)
    {
        _teacherService = teacherService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _adminService = adminService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var cls = await _adminService.GetClassesAsync(schoolId);
        Classes = new ObservableCollection<Class>(cls);
        var subs = await _adminService.GetSubjectsAsync(schoolId);
        Subjects = new ObservableCollection<Subject>(subs);
        _ = LoadNotesAsync();
    }

    [RelayCommand]
    private async Task LoadNotesAsync()
    {
        var items = await _teacherService.GetTutorialNotesAsync(SelectedClass?.Id, SelectedSubject?.Id);
        Notes = new ObservableCollection<TutorialNote>(items);
    }

    [RelayCommand]
    private void StartEditNote(TutorialNote? note)
    {
        if (note == null)
            return;

        SelectedNote = note;
        NewTitle = note.Title;
        NewContent = note.Content ?? string.Empty;
        SelectedClass = Classes.FirstOrDefault(c => c.Id == note.ClassId);
        SelectedSubject = Subjects.FirstOrDefault(s => s.Id == note.SubjectId);
        IsEditingNote = true;
    }

    [RelayCommand]
    private void CancelEditNote()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SaveNoteAsync()
    {
        if (!ValidateRequired(NewTitle, "Title", _dialogService)
            || !ValidateRequired(NewContent, "Content", _dialogService))
        {
            return;
        }

        if (IsEditingNote && SelectedNote != null)
        {
            SelectedNote.Title = NewTitle;
            SelectedNote.Content = NewContent;
            SelectedNote.ClassId = SelectedClass?.Id;
            SelectedNote.SubjectId = SelectedSubject?.Id;

            await _teacherService.UpdateTutorialNoteAsync(SelectedNote);
            _dialogService.ShowInfo("Tutorial note updated.");
        }
        else
        {
            var note = new TutorialNote
            {
                Title = NewTitle,
                Content = NewContent,
                ClassId = SelectedClass?.Id,
                SubjectId = SelectedSubject?.Id,
                PostedByUserId = _sessionService.CurrentUser?.Id ?? 0
            };

            await _teacherService.CreateTutorialNoteAsync(note);
            _dialogService.ShowInfo("Tutorial note added.");
        }

        await LoadNotesAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeleteNoteAsync(TutorialNote note)
    {
        if (_dialogService.ShowConfirm($"Delete note '{note.Title}'?"))
        {
            await _teacherService.DeleteTutorialNoteAsync(note.Id);
            await LoadNotesAsync();

            if (SelectedNote?.Id == note.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedNote = null;
        IsEditingNote = false;
        NewTitle = string.Empty;
        NewContent = string.Empty;
    }
}
