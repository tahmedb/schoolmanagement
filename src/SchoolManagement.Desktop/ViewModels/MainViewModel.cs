using System.Collections.ObjectModel;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagement.Desktop.Services;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Desktop.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    private readonly ISessionService _sessionService;
    private readonly INavigationService _navigationService;
    private readonly IDialogService _dialogService;
    private readonly ISuperAdminService _superAdminService;

    [ObservableProperty]
    private string _userFullName = string.Empty;

    [ObservableProperty]
    private string _userRole = string.Empty;

    [ObservableProperty]
    private UserControl? _currentView;

    [ObservableProperty]
    private ObservableCollection<MenuItem> _menuItems = new();

    public MainViewModel(ISessionService sessionService, INavigationService navigationService,
                         IDialogService dialogService, ISuperAdminService superAdminService)
    {
        _sessionService = sessionService;
        _navigationService = navigationService;
        _dialogService = dialogService;
        _superAdminService = superAdminService;

        UserFullName = sessionService.CurrentUser?.FullName ?? "User";
        UserRole = sessionService.CurrentRole.ToString();

        _navigationService.NavigationChanged += view => CurrentView = view;
        LoadMenu();
        LoadDashboardView();
    }

    private void LoadMenu()
    {
        MenuItems.Clear();
        var role = _sessionService.CurrentRole;

        if (role == Role.SuperAdmin)
        {
            MenuItems.Add(new MenuItem("Dashboard", LoadDashboardViewCommand));
            MenuItems.Add(new MenuItem("Profile", LoadProfileViewCommand));
            MenuItems.Add(new MenuItem("Site Menus", LoadSiteMenusViewCommand));
            MenuItems.Add(new MenuItem("Site Links", LoadSiteLinksViewCommand));
            MenuItems.Add(new MenuItem("Pages", LoadPagesViewCommand));
            MenuItems.Add(new MenuItem("Schools", LoadSchoolsViewCommand));
            MenuItems.Add(new MenuItem("Site Admins", LoadSiteAdminsViewCommand));
            MenuItems.Add(new MenuItem("College Requests", LoadCollegeRequestsViewCommand));
            MenuItems.Add(new MenuItem("Site Usage", LoadSiteUsageViewCommand));
            MenuItems.Add(new MenuItem("Record Management", LoadRecordManagementViewCommand));
            MenuItems.Add(new MenuItem("Quota", LoadQuotaViewCommand));
            MenuItems.Add(new MenuItem("Inbox", LoadInboxViewCommand));
            MenuItems.Add(new MenuItem("Alerts", LoadAlertsViewCommand));
            MenuItems.Add(new MenuItem("Feedback", LoadFeedbackViewCommand));
        }
        else if (role == Role.Admin)
        {
            MenuItems.Add(new MenuItem("Dashboard", LoadDashboardViewCommand));
            MenuItems.Add(new MenuItem("Profile", LoadProfileViewCommand));
            MenuItems.Add(new MenuItem("Manage Users", LoadUsersViewCommand));
            MenuItems.Add(new MenuItem("Classes", LoadClassesViewCommand));
            MenuItems.Add(new MenuItem("Subjects", LoadSubjectsViewCommand));
            MenuItems.Add(new MenuItem("Events", LoadEventsViewCommand));
            MenuItems.Add(new MenuItem("News", LoadNewsViewCommand));
            MenuItems.Add(new MenuItem("About College", LoadAboutCollegeViewCommand));
            MenuItems.Add(new MenuItem("Configuration", LoadConfigurationViewCommand));
            MenuItems.Add(new MenuItem("Holidays", LoadHolidaysViewCommand));
            MenuItems.Add(new MenuItem("Bus Schedules", LoadBusSchedulesViewCommand));
            MenuItems.Add(new MenuItem("Promotions", LoadPromotionsViewCommand));
            MenuItems.Add(new MenuItem("User Logs", LoadUserLogsViewCommand));
            MenuItems.Add(new MenuItem("Inbox", LoadInboxViewCommand));
        }
        else if (role == Role.Accounts)
        {
            MenuItems.Add(new MenuItem("Dashboard", LoadDashboardViewCommand));
            MenuItems.Add(new MenuItem("Profile", LoadProfileViewCommand));
            MenuItems.Add(new MenuItem("Daily Expenses", LoadDailyExpensesViewCommand));
            MenuItems.Add(new MenuItem("Monthly Reports", LoadMonthlyReportsViewCommand));
            MenuItems.Add(new MenuItem("Salaries", LoadSalariesViewCommand));
            MenuItems.Add(new MenuItem("Student Fees", LoadStudentFeesViewCommand));
            MenuItems.Add(new MenuItem("Inbox", LoadInboxViewCommand));
        }
        else if (role == Role.Principal)
        {
            MenuItems.Add(new MenuItem("Dashboard", LoadDashboardViewCommand));
            MenuItems.Add(new MenuItem("Profile", LoadProfileViewCommand));
            MenuItems.Add(new MenuItem("Attendance", LoadAttendanceViewCommand));
            MenuItems.Add(new MenuItem("Time Table", LoadTimeTableViewCommand));
            MenuItems.Add(new MenuItem("Notices", LoadNoticesViewCommand));
            MenuItems.Add(new MenuItem("Leave Applications", LoadLeaveApplicationsViewCommand));
            MenuItems.Add(new MenuItem("Fees", LoadFeesViewCommand));
            MenuItems.Add(new MenuItem("Bus Details", LoadBusDetailManageViewCommand));
            MenuItems.Add(new MenuItem("Bus Schedules", LoadBusScheduleManageViewCommand));
            MenuItems.Add(new MenuItem("Birthday Greetings", LoadBirthdayGreetingViewCommand));
            MenuItems.Add(new MenuItem("Reminders", LoadReminderViewCommand));
            MenuItems.Add(new MenuItem("Student Details", LoadStudentDetailViewCommand));
            MenuItems.Add(new MenuItem("Teacher Details", LoadTeacherDetailViewCommand));
            MenuItems.Add(new MenuItem("Staff Details", LoadStaffDetailViewCommand));
            MenuItems.Add(new MenuItem("Academic Reports", LoadStudentAcademicReportViewCommand));
            MenuItems.Add(new MenuItem("Inbox", LoadInboxViewCommand));
        }
        else if (role == Role.Teacher)
        {
            MenuItems.Add(new MenuItem("Dashboard", LoadDashboardViewCommand));
            MenuItems.Add(new MenuItem("Profile", LoadProfileViewCommand));
            MenuItems.Add(new MenuItem("Attendance", LoadTeacherAttendanceViewCommand));
            MenuItems.Add(new MenuItem("Time Table", LoadTeacherTimeTableViewCommand));
            MenuItems.Add(new MenuItem("Marks", LoadMarksViewCommand));
            MenuItems.Add(new MenuItem("Assignments", LoadAssignmentsViewCommand));
            MenuItems.Add(new MenuItem("Homework", LoadHomeworkViewCommand));
            MenuItems.Add(new MenuItem("Study Material", LoadStudyMaterialViewCommand));
            MenuItems.Add(new MenuItem("Tutorial Notes", LoadTutorialNotesViewCommand));
            MenuItems.Add(new MenuItem("Events", LoadEventsReadViewCommand));
            MenuItems.Add(new MenuItem("Exam Schedule", LoadExamScheduleReadViewCommand));
            MenuItems.Add(new MenuItem("Books", LoadBooksViewCommand));
            MenuItems.Add(new MenuItem("Library", LoadLibraryViewCommand));
            MenuItems.Add(new MenuItem("Questions", LoadQuestionsViewCommand));
            MenuItems.Add(new MenuItem("School Dress Kit", LoadSchoolDressKitViewCommand));
            MenuItems.Add(new MenuItem("Fees Detail", LoadFeesDetailViewCommand));
            MenuItems.Add(new MenuItem("Student Reports", LoadStudentReportsViewCommand));
            MenuItems.Add(new MenuItem("Inbox", LoadInboxViewCommand));
        }
        else if (role == Role.Parent || role == Role.Student)
        {
            MenuItems.Add(new MenuItem("Dashboard", LoadDashboardViewCommand));
            MenuItems.Add(new MenuItem("Profile", LoadProfileViewCommand));
            MenuItems.Add(new MenuItem("Attendance", LoadParentAttendanceViewCommand));
            MenuItems.Add(new MenuItem("Assignments", LoadParentAssignmentsViewCommand));
            MenuItems.Add(new MenuItem("Homework", LoadParentHomeworkViewCommand));
            MenuItems.Add(new MenuItem("Exam Details", LoadExamDetailsViewCommand));
            MenuItems.Add(new MenuItem("Report Card", LoadReportCardViewCommand));
            MenuItems.Add(new MenuItem("Bus Details", LoadBusDetailsViewCommand));
            MenuItems.Add(new MenuItem("Bus Schedule", LoadBusScheduleViewCommand));
            MenuItems.Add(new MenuItem("Fees Structure", LoadFeesStructureViewCommand));
            MenuItems.Add(new MenuItem("Events", LoadViewEventsViewCommand));
            MenuItems.Add(new MenuItem("Notices", LoadViewNoticesViewCommand));
            MenuItems.Add(new MenuItem("Teachers", LoadParentTeacherDetailViewCommand));
            MenuItems.Add(new MenuItem("Leave Application", LoadLeaveApplicationViewCommand));
            MenuItems.Add(new MenuItem("Time Table", LoadTimeTableReadViewCommand));
            MenuItems.Add(new MenuItem("Library", LoadLibraryDetailViewCommand));
            MenuItems.Add(new MenuItem("Reminders", LoadParentReminderViewCommand));
            MenuItems.Add(new MenuItem("Inbox", LoadInboxViewCommand));
        }
    }

    [RelayCommand] private void LoadDashboardView() => NavigateTo<Views.DashboardView>();
    [RelayCommand] private void LoadProfileView() => NavigateTo<Views.ProfileView>();
    [RelayCommand] private void LoadSiteMenusView() => NavigateTo<Views.SuperAdmin.SiteMenusView>();
    [RelayCommand] private void LoadSiteLinksView() => NavigateTo<Views.SuperAdmin.SiteLinksView>();
    [RelayCommand] private void LoadPagesView() => NavigateTo<Views.SuperAdmin.PagesView>();
    [RelayCommand] private void LoadSchoolsView() => NavigateTo<Views.SuperAdmin.SchoolsView>();
    [RelayCommand] private void LoadSiteAdminsView() => NavigateTo<Views.SuperAdmin.SiteAdminsView>();
    [RelayCommand] private void LoadCollegeRequestsView() => NavigateTo<Views.SuperAdmin.CollegeRequestsView>();
    [RelayCommand] private void LoadSiteUsageView() => NavigateTo<Views.SuperAdmin.SiteUsageView>();
    [RelayCommand] private void LoadRecordManagementView() => NavigateTo<Views.SuperAdmin.RecordManagementView>();
    [RelayCommand] private void LoadQuotaView() => NavigateTo<Views.SuperAdmin.QuotaView>();
    [RelayCommand] private void LoadInboxView() => NavigateTo<Views.SuperAdmin.InboxView>();
    [RelayCommand] private void LoadAlertsView() => NavigateTo<Views.SuperAdmin.AlertsView>();
    [RelayCommand] private void LoadFeedbackView() => NavigateTo<Views.SuperAdmin.FeedbackView>();
    [RelayCommand] private void LoadUsersView() => NavigateTo<Views.Admin.UsersView>();
    [RelayCommand] private void LoadClassesView() => NavigateTo<Views.Admin.ClassesView>();
    [RelayCommand] private void LoadSubjectsView() => NavigateTo<Views.Admin.SubjectsView>();
    [RelayCommand] private void LoadEventsView() => NavigateTo<Views.Admin.EventsView>();
    [RelayCommand] private void LoadNewsView() => NavigateTo<Views.Admin.NewsView>();
    [RelayCommand] private void LoadAttendanceView() => NavigateTo<Views.Principal.AttendanceView>();
    [RelayCommand] private void LoadTimeTableView() => NavigateTo<Views.Principal.TimeTableView>();
    [RelayCommand] private void LoadNoticesView() => NavigateTo<Views.Principal.NoticesView>();
    [RelayCommand] private void LoadLeaveApplicationsView() => NavigateTo<Views.Principal.LeaveApplicationsView>();
    [RelayCommand] private void LoadFeesView() => NavigateTo<Views.Principal.FeesView>();
    [RelayCommand] private void LoadMarksView() => NavigateTo<Views.Teacher.MarksView>();
    [RelayCommand] private void LoadAssignmentsView() => NavigateTo<Views.Teacher.AssignmentsView>();
    [RelayCommand] private void LoadHomeworkView() => NavigateTo<Views.Teacher.HomeworkView>();
    [RelayCommand] private void LoadStudyMaterialView() => NavigateTo<Views.Teacher.StudyMaterialView>();
    [RelayCommand] private void LoadExamDetailsView() => NavigateTo<Views.ParentStudent.ExamDetailsView>();
    [RelayCommand] private void LoadReportCardView() => NavigateTo<Views.ParentStudent.ReportCardView>();
    [RelayCommand] private void LoadBusDetailsView() => NavigateTo<Views.ParentStudent.BusDetailsView>();
    [RelayCommand] private void LoadDailyExpensesView() => NavigateTo<Views.Accounts.DailyExpensesView>();
    [RelayCommand] private void LoadMonthlyReportsView() => NavigateTo<Views.Accounts.MonthlyReportsView>();
    [RelayCommand] private void LoadSalariesView() => NavigateTo<Views.Accounts.SalariesView>();
    [RelayCommand] private void LoadStudentFeesView() => NavigateTo<Views.Accounts.StudentFeesView>();

    [RelayCommand] private void LoadAboutCollegeView() => NavigateTo<Views.Admin.AboutCollegeView>();
    [RelayCommand] private void LoadConfigurationView() => NavigateTo<Views.Admin.ConfigurationView>();
    [RelayCommand] private void LoadUserLogsView() => NavigateTo<Views.Admin.UserLogsView>();
    [RelayCommand] private void LoadBusSchedulesView() => NavigateTo<Views.Admin.BusSchedulesView>();
    [RelayCommand] private void LoadHolidaysView() => NavigateTo<Views.Admin.HolidaysView>();
    [RelayCommand] private void LoadPromotionsView() => NavigateTo<Views.Admin.PromotionsView>();

    [RelayCommand] private void LoadBusDetailManageView() => NavigateTo<Views.Principal.BusDetailManageView>();
    [RelayCommand] private void LoadBusScheduleManageView() => NavigateTo<Views.Principal.BusScheduleManageView>();
    [RelayCommand] private void LoadBirthdayGreetingView() => NavigateTo<Views.Principal.BirthdayGreetingView>();
    [RelayCommand] private void LoadReminderView() => NavigateTo<Views.Principal.ReminderView>();
    [RelayCommand] private void LoadStudentDetailView() => NavigateTo<Views.Principal.StudentDetailView>();
    [RelayCommand] private void LoadTeacherDetailView() => NavigateTo<Views.Principal.TeacherDetailView>();
    [RelayCommand] private void LoadStaffDetailView() => NavigateTo<Views.Principal.StaffDetailView>();
    [RelayCommand] private void LoadStudentAcademicReportView() => NavigateTo<Views.Principal.StudentAcademicReportView>();

    [RelayCommand] private void LoadTeacherAttendanceView() => NavigateTo<Views.Teacher.TeacherAttendanceView>();
    [RelayCommand] private void LoadTeacherTimeTableView() => NavigateTo<Views.Teacher.TeacherTimeTableView>();
    [RelayCommand] private void LoadTutorialNotesView() => NavigateTo<Views.Teacher.TutorialNotesView>();
    [RelayCommand] private void LoadBooksView() => NavigateTo<Views.Teacher.BooksView>();
    [RelayCommand] private void LoadLibraryView() => NavigateTo<Views.Teacher.LibraryView>();
    [RelayCommand] private void LoadQuestionsView() => NavigateTo<Views.Teacher.QuestionsView>();
    [RelayCommand] private void LoadSchoolDressKitView() => NavigateTo<Views.Teacher.SchoolDressKitView>();
    [RelayCommand] private void LoadFeesDetailView() => NavigateTo<Views.Teacher.FeesDetailView>();
    [RelayCommand] private void LoadEventsReadView() => NavigateTo<Views.Teacher.EventsReadView>();
    [RelayCommand] private void LoadExamScheduleReadView() => NavigateTo<Views.Teacher.ExamScheduleReadView>();
    [RelayCommand] private void LoadStudentReportsView() => NavigateTo<Views.Teacher.StudentReportsView>();

    [RelayCommand] private void LoadParentAttendanceView() => NavigateTo<Views.ParentStudent.AttendanceView>();
    [RelayCommand] private void LoadParentAssignmentsView() => NavigateTo<Views.ParentStudent.ViewAssignmentsView>();
    [RelayCommand] private void LoadParentHomeworkView() => NavigateTo<Views.ParentStudent.ViewHomeworkView>();
    [RelayCommand] private void LoadBusScheduleView() => NavigateTo<Views.ParentStudent.BusScheduleView>();
    [RelayCommand] private void LoadFeesStructureView() => NavigateTo<Views.ParentStudent.FeesStructureView>();

    [RelayCommand] private void LoadViewEventsView() => NavigateTo<Views.ParentStudent.ViewEventsView>();
    [RelayCommand] private void LoadViewNoticesView() => NavigateTo<Views.ParentStudent.ViewNoticesView>();
    [RelayCommand] private void LoadParentTeacherDetailView() => NavigateTo<Views.ParentStudent.TeacherDetailView>();
    [RelayCommand] private void LoadLeaveApplicationView() => NavigateTo<Views.ParentStudent.LeaveApplicationView>();
    [RelayCommand] private void LoadTimeTableReadView() => NavigateTo<Views.ParentStudent.TimeTableReadView>();
    [RelayCommand] private void LoadLibraryDetailView() => NavigateTo<Views.ParentStudent.LibraryDetailView>();
    [RelayCommand] private void LoadParentReminderView() => NavigateTo<Views.ParentStudent.ReminderView>();

    private void NavigateTo<T>() where T : UserControl
    {
        var view = App.ServiceProvider.GetRequiredService<T>();
        _navigationService.NavigateTo(view);
    }

    [RelayCommand]
    private void Logout()
    {
        if (_dialogService.ShowConfirm("Are you sure you want to logout?"))
        {
            _sessionService.Logout();
            var loginWindow = App.ServiceProvider.GetRequiredService<Views.LoginWindow>();
            loginWindow.Show();
            Close();
        }
    }

    private void Close()
    {
        foreach (System.Windows.Window window in System.Windows.Application.Current.Windows)
        {
            if (window is Views.MainWindow)
            {
                window.Close();
                break;
            }
        }
    }
}

public class MenuItem
{
    public string Title { get; }
    public IRelayCommand Command { get; }

    public MenuItem(string title, IRelayCommand command)
    {
        Title = title;
        Command = command;
    }
}
