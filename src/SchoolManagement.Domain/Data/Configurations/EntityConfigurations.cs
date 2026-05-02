using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Messaging;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Entities.Accounts;
using SchoolManagement.Domain.Entities.ParentStudent;

namespace SchoolManagement.Domain.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Username).HasMaxLength(100).IsRequired();
        builder.Property(e => e.PasswordHash).IsRequired();
        builder.Property(e => e.Email).HasMaxLength(200);
        builder.Property(e => e.FullName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Phone).HasMaxLength(20);
        builder.Property(e => e.ProfileImageUrl).HasMaxLength(500);
        builder.HasOne(e => e.School).WithMany(s => s.Users).HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(e => e.Username).IsUnique();
        builder.HasIndex(e => e.Email).IsUnique();
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class SchoolConfiguration : IEntityTypeConfiguration<School>
{
    public void Configure(EntityTypeBuilder<School> builder)
    {
        builder.ToTable("Schools");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).HasMaxLength(300).IsRequired();
        builder.Property(e => e.ContactEmail).HasMaxLength(200);
        builder.Property(e => e.ContactPhone).HasMaxLength(20);
        builder.Property(e => e.LogoUrl).HasMaxLength(500);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class SiteMenuConfiguration : IEntityTypeConfiguration<SiteMenu>
{
    public void Configure(EntityTypeBuilder<SiteMenu> builder)
    {
        builder.ToTable("SiteMenus");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Url).HasMaxLength(500);
        builder.Property(e => e.Icon).HasMaxLength(100);
        builder.Property(e => e.TargetRole).HasMaxLength(50);
        builder.HasOne(e => e.ParentMenu).WithMany(e => e.ChildMenus).HasForeignKey(e => e.ParentMenuId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class SiteLinkConfiguration : IEntityTypeConfiguration<SiteLink>
{
    public void Configure(EntityTypeBuilder<SiteLink> builder)
    {
        builder.ToTable("SiteLinks");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Url).HasMaxLength(500);
        builder.Property(e => e.TargetRole).HasMaxLength(50);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class PageConfiguration : IEntityTypeConfiguration<Page>
{
    public void Configure(EntityTypeBuilder<Page> builder)
    {
        builder.ToTable("Pages");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.PageType).HasConversion<string>().HasMaxLength(50);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class SiteAdminConfiguration : IEntityTypeConfiguration<SiteAdmin>
{
    public void Configure(EntityTypeBuilder<SiteAdmin> builder)
    {
        builder.ToTable("SiteAdmins");
        builder.HasKey(e => e.Id);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.School).WithMany(s => s.SiteAdmins).HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class CollegeRequestConfiguration : IEntityTypeConfiguration<CollegeRequest>
{
    public void Configure(EntityTypeBuilder<CollegeRequest> builder)
    {
        builder.ToTable("CollegeRequests");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.SchoolName).HasMaxLength(300).IsRequired();
        builder.Property(e => e.ContactPerson).HasMaxLength(200);
        builder.Property(e => e.Email).HasMaxLength(200);
        builder.Property(e => e.Phone).HasMaxLength(20);
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasOne(e => e.ReviewedBy).WithMany().HasForeignKey(e => e.ReviewedByUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.School).WithMany(s => s.CollegeRequests).HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class SiteUsageConfiguration : IEntityTypeConfiguration<SiteUsage>
{
    public void Configure(EntityTypeBuilder<SiteUsage> builder)
    {
        builder.ToTable("SiteUsages");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.PagePath).HasMaxLength(500);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class RecordManagementConfiguration : IEntityTypeConfiguration<RecordManagement>
{
    public void Configure(EntityTypeBuilder<RecordManagement> builder)
    {
        builder.ToTable("RecordManagements");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Action).HasMaxLength(50).IsRequired();
        builder.Property(e => e.EntityType).HasMaxLength(100).IsRequired();
        builder.HasOne(e => e.PerformedBy).WithMany().HasForeignKey(e => e.PerformedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class QuotaConfiguration : IEntityTypeConfiguration<Quota>
{
    public void Configure(EntityTypeBuilder<Quota> builder)
    {
        builder.ToTable("Quotas");
        builder.HasKey(e => e.Id);
        builder.HasOne(e => e.School).WithMany(s => s.Quotas).HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.DefinedBy).WithMany().HasForeignKey(e => e.DefinedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class InboxConfiguration : IEntityTypeConfiguration<Inbox>
{
    public void Configure(EntityTypeBuilder<Inbox> builder)
    {
        builder.ToTable("Inboxes");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Subject).HasMaxLength(300).IsRequired();
        builder.Property(e => e.AttachmentUrl).HasMaxLength(500);
        builder.HasOne(e => e.Sender).WithMany().HasForeignKey(e => e.SenderId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Receiver).WithMany().HasForeignKey(e => e.ReceiverId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.ToTable("Alerts");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.AlertType).HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.TargetRole).HasMaxLength(50);
        builder.HasOne(e => e.TargetUser).WithMany().HasForeignKey(e => e.TargetUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.CreatedBy).WithMany().HasForeignKey(e => e.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
{
    public void Configure(EntityTypeBuilder<Feedback> builder)
    {
        builder.ToTable("Feedbacks");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Subject).HasMaxLength(200).IsRequired();
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.ResolvedBy).WithMany().HasForeignKey(e => e.ResolvedByUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class PrincipalConfiguration : IEntityTypeConfiguration<Principal>
{
    public void Configure(EntityTypeBuilder<Principal> builder)
    {
        builder.ToTable("Principals");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Qualification).HasMaxLength(200);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.ToTable("Teachers");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Qualification).HasMaxLength(200);
        builder.Property(e => e.Specialization).HasMaxLength(200);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class ParentConfiguration : IEntityTypeConfiguration<Parent>
{
    public void Configure(EntityTypeBuilder<Parent> builder)
    {
        builder.ToTable("Parents");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Occupation).HasMaxLength(100);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.RollNumber).HasMaxLength(50);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Parent).WithMany().HasForeignKey(e => e.ParentId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.Class).WithMany(c => c.Students).HasForeignKey(e => e.ClassId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class DataEntryOperatorConfiguration : IEntityTypeConfiguration<DataEntryOperator>
{
    public void Configure(EntityTypeBuilder<DataEntryOperator> builder)
    {
        builder.ToTable("DataEntryOperators");
        builder.HasKey(e => e.Id);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class LibrarianConfiguration : IEntityTypeConfiguration<Librarian>
{
    public void Configure(EntityTypeBuilder<Librarian> builder)
    {
        builder.ToTable("Librarians");
        builder.HasKey(e => e.Id);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("Events");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Location).HasMaxLength(300);
        builder.Property(e => e.TargetRole).HasMaxLength(50);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.CreatedBy).WithMany().HasForeignKey(e => e.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class NewsConfiguration : IEntityTypeConfiguration<News>
{
    public void Configure(EntityTypeBuilder<News> builder)
    {
        builder.ToTable("News");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.ImageUrl).HasMaxLength(500);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.CreatedBy).WithMany().HasForeignKey(e => e.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class AboutCollegeConfiguration : IEntityTypeConfiguration<AboutCollege>
{
    public void Configure(EntityTypeBuilder<AboutCollege> builder)
    {
        builder.ToTable("AboutColleges");
        builder.HasKey(e => e.Id);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class UserLogConfiguration : IEntityTypeConfiguration<UserLog>
{
    public void Configure(EntityTypeBuilder<UserLog> builder)
    {
        builder.ToTable("UserLogs");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Action).HasMaxLength(100).IsRequired();
        builder.Property(e => e.IpAddress).HasMaxLength(50);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class ConfigurationConfiguration : IEntityTypeConfiguration<Configuration>
{
    public void Configure(EntityTypeBuilder<Configuration> builder)
    {
        builder.ToTable("Configurations");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ConfigKey).HasMaxLength(200).IsRequired();
        builder.Property(e => e.ConfigValue).IsRequired();
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class ClassConfiguration : IEntityTypeConfiguration<Class>
{
    public void Configure(EntityTypeBuilder<Class> builder)
    {
        builder.ToTable("Classes");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ClassName).HasMaxLength(100).IsRequired();
        builder.Property(e => e.Section).HasMaxLength(50);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.ClassTeacher).WithMany().HasForeignKey(e => e.ClassTeacherUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("Subjects");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.SubjectName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.SubjectCode).HasMaxLength(50);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.ToTable("Attendances");
        builder.HasKey(e => e.Id);
        builder.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.MarkedBy).WithMany().HasForeignKey(e => e.MarkedByUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class TimeTableConfiguration : IEntityTypeConfiguration<TimeTable>
{
    public void Configure(EntityTypeBuilder<TimeTable> builder)
    {
        builder.ToTable("TimeTables");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.DayOfWeek).HasMaxLength(20).IsRequired();
        builder.Property(e => e.RoomNumber).HasMaxLength(50);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Class).WithMany().HasForeignKey(e => e.ClassId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.Subject).WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.Teacher).WithMany().HasForeignKey(e => e.TeacherId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    public void Configure(EntityTypeBuilder<Assignment> builder)
    {
        builder.ToTable("Assignments");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.AttachmentUrl).HasMaxLength(500);
        builder.HasOne(e => e.Class).WithMany().HasForeignKey(e => e.ClassId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Subject).WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.PostedBy).WithMany().HasForeignKey(e => e.PostedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class HomeworkConfiguration : IEntityTypeConfiguration<Homework>
{
    public void Configure(EntityTypeBuilder<Homework> builder)
    {
        builder.ToTable("Homeworks");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.AttachmentUrl).HasMaxLength(500);
        builder.HasOne(e => e.Class).WithMany().HasForeignKey(e => e.ClassId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Subject).WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.PostedBy).WithMany().HasForeignKey(e => e.PostedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class ExamScheduleConfiguration : IEntityTypeConfiguration<ExamSchedule>
{
    public void Configure(EntityTypeBuilder<ExamSchedule> builder)
    {
        builder.ToTable("ExamSchedules");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ExamName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.RoomNumber).HasMaxLength(50);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Class).WithMany().HasForeignKey(e => e.ClassId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.Subject).WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class NoticeConfiguration : IEntityTypeConfiguration<Notice>
{
    public void Configure(EntityTypeBuilder<Notice> builder)
    {
        builder.ToTable("Notices");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.TargetRole).HasMaxLength(50);
        builder.Property(e => e.AttachmentUrl).HasMaxLength(500);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.PostedBy).WithMany().HasForeignKey(e => e.PostedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class LeaveApplicationConfiguration : IEntityTypeConfiguration<LeaveApplication>
{
    public void Configure(EntityTypeBuilder<LeaveApplication> builder)
    {
        builder.ToTable("LeaveApplications");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Reason).IsRequired();
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.ApprovedBy).WithMany().HasForeignKey(e => e.ApprovedByUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class FeeConfiguration : IEntityTypeConfiguration<Fee>
{
    public void Configure(EntityTypeBuilder<Fee> builder)
    {
        builder.ToTable("Fees");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.FeeName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.TransactionId).HasMaxLength(100);
        builder.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class ReminderConfiguration : IEntityTypeConfiguration<Reminder>
{
    public void Configure(EntityTypeBuilder<Reminder> builder)
    {
        builder.ToTable("Reminders");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class BirthdayGreetingConfiguration : IEntityTypeConfiguration<BirthdayGreeting>
{
    public void Configure(EntityTypeBuilder<BirthdayGreeting> builder)
    {
        builder.ToTable("BirthdayGreetings");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.GreetingMessage).HasMaxLength(500);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class BusScheduleConfiguration : IEntityTypeConfiguration<BusSchedule>
{
    public void Configure(EntityTypeBuilder<BusSchedule> builder)
    {
        builder.ToTable("BusSchedules");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.RouteName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.DriverName).HasMaxLength(100);
        builder.Property(e => e.DriverPhone).HasMaxLength(20);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class BusDetailConfiguration : IEntityTypeConfiguration<BusDetail>
{
    public void Configure(EntityTypeBuilder<BusDetail> builder)
    {
        builder.ToTable("BusDetails");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.BusNumber).HasMaxLength(50).IsRequired();
        builder.Property(e => e.BusModel).HasMaxLength(100);
        builder.Property(e => e.DriverName).HasMaxLength(100);
        builder.Property(e => e.DriverPhone).HasMaxLength(20);
        builder.Property(e => e.Route).HasMaxLength(500);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class StudentReportConfiguration : IEntityTypeConfiguration<StudentReport>
{
    public void Configure(EntityTypeBuilder<StudentReport> builder)
    {
        builder.ToTable("StudentReports");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ReportType).HasMaxLength(100).IsRequired();
        builder.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.GeneratedBy).WithMany().HasForeignKey(e => e.GeneratedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class MarkConfiguration : IEntityTypeConfiguration<Mark>
{
    public void Configure(EntityTypeBuilder<Mark> builder)
    {
        builder.ToTable("Marks");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ExamName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Score).HasColumnType("decimal(18,2)");
        builder.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Subject).WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.EnteredBy).WithMany().HasForeignKey(e => e.EnteredByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class TutorialNoteConfiguration : IEntityTypeConfiguration<TutorialNote>
{
    public void Configure(EntityTypeBuilder<TutorialNote> builder)
    {
        builder.ToTable("TutorialNotes");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.AttachmentUrl).HasMaxLength(500);
        builder.HasOne(e => e.Class).WithMany().HasForeignKey(e => e.ClassId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.Subject).WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.PostedBy).WithMany().HasForeignKey(e => e.PostedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class StudyMaterialConfiguration : IEntityTypeConfiguration<StudyMaterial>
{
    public void Configure(EntityTypeBuilder<StudyMaterial> builder)
    {
        builder.ToTable("StudyMaterials");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.FileUrl).HasMaxLength(500);
        builder.Property(e => e.MaterialType).HasMaxLength(50);
        builder.HasOne(e => e.Class).WithMany().HasForeignKey(e => e.ClassId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.Subject).WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.PostedBy).WithMany().HasForeignKey(e => e.PostedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(300).IsRequired();
        builder.Property(e => e.Author).HasMaxLength(200);
        builder.Property(e => e.Isbn).HasMaxLength(50);
        builder.Property(e => e.Publisher).HasMaxLength(200);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class LibraryConfiguration : IEntityTypeConfiguration<Library>
{
    public void Configure(EntityTypeBuilder<Library> builder)
    {
        builder.ToTable("Libraries");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.LibraryName).HasMaxLength(200);
        builder.Property(e => e.LibrarianName).HasMaxLength(200);
        builder.Property(e => e.ContactPhone).HasMaxLength(20);
        builder.Property(e => e.Location).HasMaxLength(300);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions");
        builder.HasKey(e => e.Id);
        builder.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Subject).WithMany().HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(e => e.AnsweredBy).WithMany().HasForeignKey(e => e.AnsweredByUserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class SchoolDressKitConfiguration : IEntityTypeConfiguration<SchoolDressKit>
{
    public void Configure(EntityTypeBuilder<SchoolDressKit> builder)
    {
        builder.ToTable("SchoolDressKits");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.KitName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.Price).HasColumnType("decimal(18,2)");
        builder.Property(e => e.SizeOptions).HasMaxLength(200);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class HolidayConfiguration : IEntityTypeConfiguration<Holiday>
{
    public void Configure(EntityTypeBuilder<Holiday> builder)
    {
        builder.ToTable("Holidays");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.HolidayName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class ReportCardConfiguration : IEntityTypeConfiguration<ReportCard>
{
    public void Configure(EntityTypeBuilder<ReportCard> builder)
    {
        builder.ToTable("ReportCards");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ExamName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Term).HasMaxLength(50);
        builder.Property(e => e.Grade).HasMaxLength(10);
        builder.Property(e => e.Percentage).HasColumnType("decimal(18,2)");
        builder.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.GeneratedBy).WithMany().HasForeignKey(e => e.GeneratedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class StudentFeeConfiguration : IEntityTypeConfiguration<StudentFee>
{
    public void Configure(EntityTypeBuilder<StudentFee> builder)
    {
        builder.ToTable("StudentFees");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.FeeType).HasMaxLength(100).IsRequired();
        builder.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        builder.Property(e => e.PaidAmount).HasColumnType("decimal(18,2)");
        builder.Property(e => e.Balance).HasColumnType("decimal(18,2)");
        builder.Property(e => e.TransactionId).HasMaxLength(100);
        builder.Property(e => e.PaymentMethod).HasMaxLength(50);
        builder.HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class SalaryConfiguration : IEntityTypeConfiguration<Salary>
{
    public void Configure(EntityTypeBuilder<Salary> builder)
    {
        builder.ToTable("Salaries");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.BaseSalary).HasColumnType("decimal(18,2)");
        builder.Property(e => e.Allowances).HasColumnType("decimal(18,2)");
        builder.Property(e => e.Deductions).HasColumnType("decimal(18,2)");
        builder.Property(e => e.NetSalary).HasColumnType("decimal(18,2)");
        builder.Property(e => e.TransactionId).HasMaxLength(100);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Employee).WithMany().HasForeignKey(e => e.EmployeeUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class DailyExpenseConfiguration : IEntityTypeConfiguration<DailyExpense>
{
    public void Configure(EntityTypeBuilder<DailyExpense> builder)
    {
        builder.ToTable("DailyExpenses");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ExpenseCategory).HasMaxLength(100).IsRequired();
        builder.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        builder.Property(e => e.ReceiptUrl).HasMaxLength(500);
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.EnteredBy).WithMany().HasForeignKey(e => e.EnteredByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}

public class MonthlyReportConfiguration : IEntityTypeConfiguration<MonthlyReport>
{
    public void Configure(EntityTypeBuilder<MonthlyReport> builder)
    {
        builder.ToTable("MonthlyReports");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TotalIncome).HasColumnType("decimal(18,2)");
        builder.Property(e => e.TotalExpenses).HasColumnType("decimal(18,2)");
        builder.Property(e => e.NetBalance).HasColumnType("decimal(18,2)");
        builder.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.GeneratedBy).WithMany().HasForeignKey(e => e.GeneratedByUserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
