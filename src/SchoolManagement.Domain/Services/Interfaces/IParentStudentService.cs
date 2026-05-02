using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.ParentStudent;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Entities.Teacher;

namespace SchoolManagement.Domain.Services.Interfaces;

public interface IParentStudentService
{
    Task<Student?> GetStudentByUserIdAsync(int userId);
    Task<IEnumerable<Student>> GetStudentsByParentUserIdAsync(int parentUserId);

    Task<IEnumerable<ExamSchedule>> GetExamSchedulesAsync(int schoolId, int? classId = null);

    Task<IEnumerable<ReportCard>> GetReportCardsAsync(int studentId);
    Task<ReportCard> GetLatestReportCardAsync(int studentId);

    Task<IEnumerable<BusDetail>> GetBusDetailsAsync(int schoolId);
    Task<IEnumerable<BusSchedule>> GetBusSchedulesAsync(int schoolId);

    Task<IEnumerable<Attendance>> GetAttendanceAsync(int studentId);

    Task<IEnumerable<Assignment>> GetAssignmentsAsync(int classId);
    Task<IEnumerable<Homework>> GetHomeworkAsync(int classId);

    Task<IEnumerable<Fee>> GetFeesAsync(int studentId);

    Task<IEnumerable<Event>> GetEventsAsync(int schoolId);
    Task<IEnumerable<Notice>> GetNoticesAsync(int schoolId);
    Task<IEnumerable<Teacher>> GetTeacherDetailsAsync(int schoolId);
    Task<IEnumerable<TimeTable>> GetTimeTableAsync(int schoolId, int? classId = null);
    Task<Library?> GetLibraryAsync(int schoolId);
    Task<IEnumerable<LeaveApplication>> GetLeaveApplicationsAsync(int studentUserId);
    Task<LeaveApplication> CreateLeaveApplicationAsync(LeaveApplication leave);
}
