using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Principal;

public partial class BirthdayGreetingViewModel : BaseViewModel
{
    private readonly IPrincipalService _principalService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<BirthdayGreeting> _greetings = new();
    [ObservableProperty] private int _userId;
    [ObservableProperty] private string _greetingMessage = string.Empty;
    [ObservableProperty] private DateTime _birthDate = DateTime.Today;

    public BirthdayGreetingViewModel(IPrincipalService principalService, ISessionService sessionService, IDialogService dialogService)
    {
        _principalService = principalService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadGreetingsAsync();
    }

    [RelayCommand]
    private async Task LoadGreetingsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var items = await _principalService.GetBirthdayGreetingsAsync(schoolId);
        Greetings = new ObservableCollection<BirthdayGreeting>(items);
    }

    [RelayCommand]
    private async Task AddGreetingAsync()
    {
        if (string.IsNullOrWhiteSpace(GreetingMessage))
        {
            _dialogService.ShowWarning("Greeting message is required.");
            return;
        }
        var greeting = new BirthdayGreeting
        {
            SchoolId = _sessionService.CurrentUser?.SchoolId ?? 0,
            UserId = UserId,
            GreetingMessage = GreetingMessage,
            BirthDate = BirthDate
        };
        await _principalService.CreateBirthdayGreetingAsync(greeting);
        await LoadGreetingsAsync();
        GreetingMessage = string.Empty;
    }
}
