using SchoolManagement.Domain.Entities.ParentStudent;
using SchoolManagement.Domain.Entities.Principal;

namespace SchoolManagement.Domain.Services.Interfaces;

public interface IParentStudentService
{
    Task<IEnumerable<ExamSchedule>> GetExamSchedulesAsync(int schoolId, int? classId = null);

    Task<IEnumerable<ReportCard>> GetReportCardsAsync(int studentId);
    Task<ReportCard> GetLatestReportCardAsync(int studentId);

    Task<IEnumerable<BusDetail>> GetBusDetailsAsync(int schoolId);
    Task<IEnumerable<BusSchedule>> GetBusSchedulesAsync(int schoolId);

    Task<IEnumerable<Attendance>> GetAttendanceAsync(int studentId);

    Task<IEnumerable<Assignment>> GetAssignmentsAsync(int classId);
    Task<IEnumerable<Homework>> GetHomeworkAsync(int classId);

    Task<IEnumerable<Fee>> GetFeesAsync(int studentId);
}
