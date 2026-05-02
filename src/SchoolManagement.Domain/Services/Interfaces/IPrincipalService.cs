using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Teacher;

namespace SchoolManagement.Domain.Services.Interfaces;

public interface IPrincipalService
{
    Task<IEnumerable<Attendance>> GetAttendanceByClassAsync(int classId, DateTime date);
    Task<IEnumerable<Attendance>> GetAttendanceByStudentAsync(int studentId);
    Task MarkAttendanceAsync(Attendance attendance);
    Task MarkBulkAttendanceAsync(IEnumerable<Attendance> attendances);

    Task<IEnumerable<TimeTable>> GetTimeTableAsync(int schoolId, int? classId = null);
    Task<TimeTable> CreateTimeTableEntryAsync(TimeTable entry);
    Task<TimeTable> UpdateTimeTableEntryAsync(TimeTable entry);
    Task DeleteTimeTableEntryAsync(int id);

    Task<IEnumerable<Notice>> GetNoticesAsync(int schoolId);
    Task<Notice> CreateNoticeAsync(Notice notice);
    Task<Notice> UpdateNoticeAsync(Notice notice);
    Task DeleteNoticeAsync(int id);

    Task<IEnumerable<LeaveApplication>> GetLeaveApplicationsAsync(int schoolId);
    Task<IEnumerable<LeaveApplication>> GetPendingLeaveApplicationsAsync(int schoolId);
    Task<LeaveApplication> ApproveLeaveAsync(int leaveId, int approvedByUserId);
    Task<LeaveApplication> RejectLeaveAsync(int leaveId, int approvedByUserId, string? remarks);

    Task<IEnumerable<Fee>> GetFeesAsync(int schoolId, int? studentId = null);
    Task<Fee> UpdateFeeStatusAsync(int feeId, string status, string? transactionId);

    Task<IEnumerable<ExamSchedule>> GetExamSchedulesAsync(int schoolId, int? classId = null);

    Task<IEnumerable<BusDetail>> GetBusDetailsAsync(int schoolId);
    Task<BusDetail> CreateBusDetailAsync(BusDetail bus);
    Task<BusDetail> UpdateBusDetailAsync(BusDetail bus);
    Task DeleteBusDetailAsync(int id);

    Task<IEnumerable<BusSchedule>> GetBusSchedulesAsync(int schoolId);
    Task<BusSchedule> CreateBusScheduleAsync(BusSchedule schedule);
    Task<BusSchedule> UpdateBusScheduleAsync(BusSchedule schedule);
    Task DeleteBusScheduleAsync(int id);

    Task<IEnumerable<BirthdayGreeting>> GetBirthdayGreetingsAsync(int schoolId);
    Task<BirthdayGreeting> CreateBirthdayGreetingAsync(BirthdayGreeting greeting);

    Task<IEnumerable<Reminder>> GetRemindersAsync(int userId);
    Task<Reminder> CreateReminderAsync(Reminder reminder);
    Task<Reminder> CompleteReminderAsync(int id);

    Task<IEnumerable<Student>> GetStudentDetailsAsync(int schoolId);
    Task<IEnumerable<Teacher>> GetTeacherDetailsAsync(int schoolId);
    Task<IEnumerable<User>> GetStaffDetailsAsync(int schoolId);

    Task<IEnumerable<StudentReport>> GetStudentReportsAsync(int studentId);
    Task<StudentReport> GenerateStudentReportAsync(StudentReport report);
}
