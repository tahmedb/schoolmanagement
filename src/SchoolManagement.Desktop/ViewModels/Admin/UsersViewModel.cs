using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Admin;

public partial class UsersViewModel : BaseViewModel
{
    private readonly IAdminService _adminService;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _sessionService;

    [ObservableProperty]
    private ObservableCollection<User> _users = new();

    [ObservableProperty]
    private ObservableCollection<Class> _classes = new();

    [ObservableProperty]
    private string _newUsername = string.Empty;

    [ObservableProperty]
    private string _newFullName = string.Empty;

    [ObservableProperty]
    private string _newEmail = string.Empty;

    [ObservableProperty]
    private string _newPassword = string.Empty;

    [ObservableProperty]
    private string _newRole = "Teacher";

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private Class? _newStudentClass;

    [ObservableProperty]
    private string _newStudentRollNumber = string.Empty;

    public bool IsStudentRole => NewRole == "Student";

    partial void OnNewRoleChanged(string value)
    {
        OnPropertyChanged(nameof(IsStudentRole));
    }

    public UsersViewModel(IAdminService adminService, IDialogService dialogService, ISessionService sessionService)
    {
        _adminService = adminService;
        _dialogService = dialogService;
        _sessionService = sessionService;
        _ = LoadUsersAsync();
        _ = LoadClassesAsync();
    }

    [RelayCommand]
    private async Task LoadUsersAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading users...");
        try
        {
            var items = await _adminService.GetUsersBySchoolAsync(schoolId);
            Users = new ObservableCollection<User>(items);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to load users: {ex.Message}");
        }
        finally
        {
            SetBusy(false);
        }
    }

    [RelayCommand]
    private async Task LoadClassesAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        try
        {
            var items = await _adminService.GetClassesAsync(schoolId);
            Classes = new ObservableCollection<Class>(items);
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to load classes: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task AddUserAsync()
    {
        if (string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(NewFullName) || string.IsNullOrWhiteSpace(NewPassword))
        {
            _dialogService.ShowWarning("Username, full name, and password are required.");
            return;
        }

        SetBusy(true, "Creating user...");
        try
        {
            var schoolId = _sessionService.CurrentUser?.SchoolId;

            var user = new User
            {
                Username = NewUsername,
                FullName = NewFullName,
                Email = NewEmail,
                SchoolId = schoolId,
                Role = Enum.Parse<Domain.Enums.Role>(NewRole),
                IsActive = true
            };

            await _adminService.CreateUserAsync(user, NewPassword);

            if (NewRole == "Student" && schoolId.HasValue)
            {
                var student = new Student
                {
                    UserId = user.Id,
                    SchoolId = schoolId.Value,
                    ClassId = NewStudentClass?.Id,
                    RollNumber = string.IsNullOrWhiteSpace(NewStudentRollNumber) ? null : NewStudentRollNumber,
                    AdmissionDate = DateTime.UtcNow,
                    IsActive = true
                };
                await _adminService.CreateStudentAsync(student);
            }

            _dialogService.ShowInfo("User created successfully.");
            await LoadUsersAsync();
            ResetForm();
        }
        catch (Exception ex)
        {
            _dialogService.ShowError($"Failed to create user: {ex.Message}");
        }
        finally
        {
            SetBusy(false);
        }
    }

    [RelayCommand]
    private async Task ToggleUserActiveAsync(User user)
    {
        var action = user.IsActive ? "deactivate" : "activate";
        if (_dialogService.ShowConfirm($"{action} user '{user.FullName}'?"))
        {
            try
            {
                await _adminService.ToggleUserActiveAsync(user.Id);
                await LoadUsersAsync();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Failed to {action} user: {ex.Message}");
            }
        }
    }

    private void ResetForm()
    {
        NewUsername = string.Empty;
        NewFullName = string.Empty;
        NewEmail = string.Empty;
        NewPassword = string.Empty;
        NewStudentRollNumber = string.Empty;
        NewStudentClass = null;
    }
}
