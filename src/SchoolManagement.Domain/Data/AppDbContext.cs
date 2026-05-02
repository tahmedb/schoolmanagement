using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Entities.Accounts;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Messaging;
using SchoolManagement.Domain.Entities.ParentStudent;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Data.Configurations;

namespace SchoolManagement.Domain.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<School> Schools => Set<School>();
    public DbSet<SiteMenu> SiteMenus => Set<SiteMenu>();
    public DbSet<SiteLink> SiteLinks => Set<SiteLink>();
    public DbSet<Page> Pages => Set<Page>();
    public DbSet<SiteAdmin> SiteAdmins => Set<SiteAdmin>();
    public DbSet<CollegeRequest> CollegeRequests => Set<CollegeRequest>();
    public DbSet<SiteUsage> SiteUsages => Set<SiteUsage>();
    public DbSet<RecordManagement> RecordManagements => Set<RecordManagement>();
    public DbSet<Quota> Quotas => Set<Quota>();
    public DbSet<Inbox> Inboxes => Set<Inbox>();
    public DbSet<Alert> Alerts => Set<Alert>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();
    public DbSet<Principal> Principals => Set<Principal>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Parent> Parents => Set<Parent>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<DataEntryOperator> DataEntryOperators => Set<DataEntryOperator>();
    public DbSet<Librarian> Librarians => Set<Librarian>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<News> News => Set<News>();
    public DbSet<AboutCollege> AboutColleges => Set<AboutCollege>();
    public DbSet<UserLog> UserLogs => Set<UserLog>();
    public DbSet<Configuration> Configurations => Set<Configuration>();
    public DbSet<Class> Classes => Set<Class>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<TimeTable> TimeTables => Set<TimeTable>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<Homework> Homeworks => Set<Homework>();
    public DbSet<ExamSchedule> ExamSchedules => Set<ExamSchedule>();
    public DbSet<Notice> Notices => Set<Notice>();
    public DbSet<LeaveApplication> LeaveApplications => Set<LeaveApplication>();
    public DbSet<Fee> Fees => Set<Fee>();
    public DbSet<Reminder> Reminders => Set<Reminder>();
    public DbSet<BirthdayGreeting> BirthdayGreetings => Set<BirthdayGreeting>();
    public DbSet<BusSchedule> BusSchedules => Set<BusSchedule>();
    public DbSet<BusDetail> BusDetails => Set<BusDetail>();
    public DbSet<StudentReport> StudentReports => Set<StudentReport>();
    public DbSet<Mark> Marks => Set<Mark>();
    public DbSet<TutorialNote> TutorialNotes => Set<TutorialNote>();
    public DbSet<StudyMaterial> StudyMaterials => Set<StudyMaterial>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Library> Libraries => Set<Library>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<SchoolDressKit> SchoolDressKits => Set<SchoolDressKit>();
    public DbSet<Holiday> Holidays => Set<Holiday>();
    public DbSet<ReportCard> ReportCards => Set<ReportCard>();
    public DbSet<StudentFee> StudentFees => Set<StudentFee>();
    public DbSet<Salary> Salaries => Set<Salary>();
    public DbSet<DailyExpense> DailyExpenses => Set<DailyExpense>();
    public DbSet<MonthlyReport> MonthlyReports => Set<MonthlyReport>();
    public DbSet<Promotion> Promotions => Set<Promotion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
