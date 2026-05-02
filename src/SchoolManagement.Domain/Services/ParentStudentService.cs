using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Data;
using SchoolManagement.Domain.Entities.ParentStudent;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Domain.Services;

public class ParentStudentService : IParentStudentService
{
    private readonly AppDbContext _context;

    public ParentStudentService(AppDbContext context)
    {
        _context = context;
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
            .Where(b => b.SchoolId == schoolId)
            .OrderBy(b => b.RouteName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Attendance>> GetAttendanceAsync(int studentId)
    {
        return await _context.Attendances
            .Where(a => a.StudentId == studentId)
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
}
