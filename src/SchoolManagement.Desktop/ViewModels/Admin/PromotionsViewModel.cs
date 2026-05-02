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
    [ObservableProperty] private Promotion? _selectedPromotion;
    [ObservableProperty] private bool _isEditingPromotion;

    public string SavePromotionActionText => IsEditingPromotion ? "Update" : "Promote";

    partial void OnIsEditingPromotionChanged(bool value)
    {
        OnPropertyChanged(nameof(SavePromotionActionText));
    }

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
    private void StartEditPromotion(Promotion? promotion)
    {
        if (promotion == null)
            return;

        SelectedPromotion = promotion;
        SelectedStudent = Students.FirstOrDefault(s => s.Id == promotion.StudentId);
        FromClass = Classes.FirstOrDefault(c => c.Id == promotion.FromClassId);
        ToClass = Classes.FirstOrDefault(c => c.Id == promotion.ToClassId);
        AcademicYear = promotion.AcademicYear;
        Remarks = promotion.Remarks ?? string.Empty;
        IsEditingPromotion = true;
    }

    [RelayCommand]
    private void CancelEditPromotion()
    {
        ResetForm();
    }

    [RelayCommand]
    private async Task SavePromotionAsync()
    {
        if (SelectedStudent == null || FromClass == null || ToClass == null)
        {
            _dialogService.ShowWarning("Please select student, from class, and to class.");
            return;
        }

        if (!ValidateRequired(AcademicYear, "Academic year", _dialogService))
            return;

        if (FromClass.Id == ToClass.Id)
        {
            _dialogService.ShowWarning("From Class and To Class cannot be the same.");
            return;
        }

        if (IsEditingPromotion && SelectedPromotion != null)
        {
            SelectedPromotion.StudentId = SelectedStudent.Id;
            SelectedPromotion.FromClassId = FromClass.Id;
            SelectedPromotion.ToClassId = ToClass.Id;
            SelectedPromotion.AcademicYear = AcademicYear;
            SelectedPromotion.Remarks = Remarks;

            await _adminService.UpdatePromotionAsync(SelectedPromotion);
            _dialogService.ShowInfo("Promotion updated.");
        }
        else
        {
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
            _dialogService.ShowInfo("Student promoted successfully.");
        }

        await LoadPromotionsAsync();
        ResetForm();
    }

    [RelayCommand]
    private async Task DeletePromotionAsync(Promotion promotion)
    {
        if (_dialogService.ShowConfirm($"Delete promotion record?"))
        {
            await _adminService.DeletePromotionAsync(promotion.Id);
            await LoadPromotionsAsync();

            if (SelectedPromotion?.Id == promotion.Id)
                ResetForm();
        }
    }

    private void ResetForm()
    {
        SelectedPromotion = null;
        IsEditingPromotion = false;
        Remarks = string.Empty;
        AcademicYear = DateTime.Today.Year + "-" + (DateTime.Today.Year + 1);
    }
}
