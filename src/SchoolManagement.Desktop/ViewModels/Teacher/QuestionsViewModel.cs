using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Teacher;

public partial class QuestionsViewModel : BaseViewModel
{
    private readonly ITeacherService _teacherService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;
    private readonly IAdminService _adminService;

    [ObservableProperty] private ObservableCollection<Question> _questions = new();
    [ObservableProperty] private ObservableCollection<Subject> _subjects = new();
    [ObservableProperty] private Subject? _selectedSubject;
    [ObservableProperty] private string _answerText = string.Empty;

    public QuestionsViewModel(ITeacherService teacherService, ISessionService sessionService, IDialogService dialogService, IAdminService adminService)
    {
        _teacherService = teacherService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _adminService = adminService;
        _ = LoadSubjectsAsync();
    }

    private async Task LoadSubjectsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _adminService.GetSubjectsAsync(schoolId);
        Subjects = new ObservableCollection<Subject>(items);
        _ = LoadQuestionsAsync();
    }

    [RelayCommand]
    private async Task LoadQuestionsAsync()
    {
        var items = await _teacherService.GetQuestionsAsync(SelectedSubject?.Id);
        Questions = new ObservableCollection<Question>(items);
    }

    [RelayCommand]
    private async Task AnswerQuestionAsync(Question question)
    {
        if (string.IsNullOrWhiteSpace(AnswerText))
        {
            _dialogService.ShowWarning("Answer text is required.");
            return;
        }
        await _teacherService.AnswerQuestionAsync(question.Id, AnswerText, _sessionService.CurrentUser?.Id ?? 0);
        await LoadQuestionsAsync();
        AnswerText = string.Empty;
    }
}
