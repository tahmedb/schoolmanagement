using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Data;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.ParentStudent;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Domain.Services;

public class ParentStudentService : IParentStudentService
{
    private readonly AppDbContext _context;

    public ParentStudentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Student?> GetStudentByUserIdAsync(int userId)
    {
        return await _context.Students
            .Include(s => s.User)
            .Include(s => s.Class)
            .FirstOrDefaultAsync(s => s.UserId == userId && !s.IsDeleted);
    }

    public async Task<IEnumerable<Student>> GetStudentsByParentUserIdAsync(int parentUserId)
    {
        return await _context.Students
            .Include(s => s.User)
            .Include(s => s.Class)
            .Include(s => s.Parent)
            .Where(s => s.Parent != null && s.Parent.UserId == parentUserId && !s.IsDeleted)
            .OrderBy(s => s.User.FullName)
            .ToListAsync();
    }

    public async Task<IEnumerable<ExamSchedule>> GetExamSchedulesAsync(int schoolId, int? classId = null)
    {
        var query = _context.ExamSchedules
            .Include(e => e.Class)
            .Include(e => e.Subject)
            .Where(e => e.SchoolId == schoolId && !e.IsDeleted);

        if (classId.HasValue)
            query = query.Where(e => e.ClassId == classId.Value);

        return await query.OrderBy(e => e.ExamDate).ThenBy(e => e.StartTime).ToListAsync();
    }

    public async Task<IEnumerable<ReportCard>> GetReportCardsAsync(int studentId)
    {
        return await _context.ReportCards
            .Where(r => r.StudentId == studentId && !r.IsDeleted)
            .OrderByDescending(r => r.GeneratedAt)
            .ToListAsync();
    }

    public async Task<ReportCard> GetLatestReportCardAsync(int studentId)
    {
        return await _context.ReportCards
            .Where(r => r.StudentId == studentId && !r.IsDeleted)
            .OrderByDescending(r => r.GeneratedAt)
            .FirstOrDefaultAsync() ?? new ReportCard();
    }

    public async Task<IEnumerable<BusDetail>> GetBusDetailsAsync(int schoolId)
    {
        return await _context.BusDetails
            .Where(b => b.SchoolId == schoolId && !b.IsDeleted)
            .OrderBy(b => b.BusNumber)
            .ToListAsync();
    }

    public async Task<IEnumerable<BusSchedule>> GetBusSchedulesAsync(int schoolId)
    {
        return await _context.BusSchedules
            .Where(b => b.SchoolId == schoolId && !b.IsDeleted)
            .OrderBy(b => b.RouteName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Attendance>> GetAttendanceAsync(int studentId)
    {
        return await _context.Attendances
            .Where(a => a.StudentId == studentId && !a.IsDeleted)
            .OrderByDescending(a => a.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Assignment>> GetAssignmentsAsync(int classId)
    {
        return await _context.Assignments
            .Include(a => a.Subject)
            .Where(a => a.ClassId == classId && !a.IsDeleted)
            .OrderByDescending(a => a.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Homework>> GetHomeworkAsync(int classId)
    {
        return await _context.Homeworks
            .Include(h => h.Subject)
            .Where(h => h.ClassId == classId && !h.IsDeleted)
            .OrderByDescending(h => h.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Fee>> GetFeesAsync(int studentId)
    {
        return await _context.Fees
            .Where(f => f.StudentId == studentId && !f.IsDeleted)
            .OrderByDescending(f => f.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Event>> GetEventsAsync(int schoolId)
    {
        return await _context.Events
            .Where(e => e.SchoolId == schoolId && !e.IsDeleted)
            .OrderByDescending(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Notice>> GetNoticesAsync(int schoolId)
    {
        return await _context.Notices
            .Include(n => n.PostedBy)
            .Where(n => n.SchoolId == schoolId && !n.IsDeleted)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Teacher>> GetTeacherDetailsAsync(int schoolId)
    {
        return await _context.Teachers
            .Include(t => t.User)
            .Where(t => t.SchoolId == schoolId && !t.IsDeleted)
            .OrderBy(t => t.User.FullName)
            .ToListAsync();
    }

    public async Task<IEnumerable<TimeTable>> GetTimeTableAsync(int schoolId, int? classId = null)
    {
        var query = _context.TimeTables
            .Include(t => t.Class)
            .Include(t => t.Subject)
            .Include(t => t.Teacher)
            .Where(t => t.SchoolId == schoolId && !t.IsDeleted);

        if (classId.HasValue)
            query = query.Where(t => t.ClassId == classId.Value);

        return await query.OrderBy(t => t.DayOfWeek).ThenBy(t => t.StartTime).ToListAsync();
    }

    public async Task<Library?> GetLibraryAsync(int schoolId)
    {
        return await _context.Libraries
            .FirstOrDefaultAsync(l => l.SchoolId == schoolId && !l.IsDeleted);
    }

    public async Task<IEnumerable<LeaveApplication>> GetLeaveApplicationsAsync(int studentUserId)
    {
        return await _context.LeaveApplications
            .Where(l => l.UserId == studentUserId && !l.IsDeleted)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();
    }

    public async Task<LeaveApplication> CreateLeaveApplicationAsync(LeaveApplication leave)
    {
        leave.CreatedAt = DateTime.UtcNow;
        leave.Status = Enums.RequestStatus.Pending;
        _context.LeaveApplications.Add(leave);
        await _context.SaveChangesAsync();
        return leave;
    }
}
