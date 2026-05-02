using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels.Admin;

public partial class PromotionsViewModel : BaseViewModel
{
    private readonly IAdminService _adminService;
    private readonly ISessionService _sessionService;
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<Promotion> _promotions = new();
    [ObservableProperty] private ObservableCollection<Student> _students = new();
    [ObservableProperty] private ObservableCollection<Class> _classes = new();
    [ObservableProperty] private Student? _selectedStudent;
    [ObservableProperty] private Class? _fromClass;
    [ObservableProperty] private Class? _toClass;
    [ObservableProperty] private string _academicYear = DateTime.Today.Year + "-" + (DateTime.Today.Year + 1);
    [ObservableProperty] private string _remarks = string.Empty;

    public PromotionsViewModel(IAdminService adminService, ISessionService sessionService, IDialogService dialogService)
    {
        _adminService = adminService;
        _sessionService = sessionService;
        _dialogService = dialogService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        var students = await _adminService.GetStudentsBySchoolAsync(schoolId);
        Students = new ObservableCollection<Student>(students);
        var classes = await _adminService.GetClassesAsync(schoolId);
        Classes = new ObservableCollection<Class>(classes);
        _ = LoadPromotionsAsync();
    }

    [RelayCommand]
    private async Task LoadPromotionsAsync()
    {
        var schoolId = _sessionService.CurrentUser?.SchoolId ?? 0;
        SetBusy(true, "Loading promotions...");
        var items = await _adminService.GetPromotionsAsync(schoolId);
        Promotions = new ObservableCollection<Promotion>(items);
        SetBusy(false);
    }

    [RelayCommand]
    private async Task PromoteStudentAsync()
    {
        if (SelectedStudent == null || FromClass == null || ToClass == null)
        {
            _dialogService.ShowWarning("Please select student, from class, and to class.");
            return;
        }
        var promotion = new Promotion
        {
            StudentId = SelectedStudent.Id,
            FromClassId = FromClass.Id,
            ToClassId = ToClass.Id,
            AcademicYear = AcademicYear,
            Remarks = Remarks,
            Status = "Promoted",
            PromotedByUserId = _sessionService.CurrentUser?.Id ?? 0
        };
        await _adminService.CreatePromotionAsync(promotion);
        await LoadPromotionsAsync();
        Remarks = string.Empty;
        _dialogService.ShowInfo("Student promoted successfully.");
    }

    [RelayCommand]
    private async Task DeletePromotionAsync(Promotion promotion)
    {
        if (_dialogService.ShowConfirm($"Delete promotion record?"))
        {
            await _adminService.DeletePromotionAsync(promotion.Id);
            await LoadPromotionsAsync();
        }
    }
}
