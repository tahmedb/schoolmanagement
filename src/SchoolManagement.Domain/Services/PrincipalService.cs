using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Data;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Domain.Services;

public class PrincipalService : IPrincipalService
{
    private readonly AppDbContext _context;

    public PrincipalService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Attendance>> GetAttendanceByClassAsync(int classId, DateTime date)
    {
        return await _context.Attendances
            .Include(a => a.Student).ThenInclude(s => s.User)
            .Where(a => a.Student.ClassId == classId && a.Date.Date == date.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Attendance>> GetAttendanceByStudentAsync(int studentId)
    {
        return await _context.Attendances
            .Where(a => a.StudentId == studentId)
            .OrderByDescending(a => a.Date)
            .ToListAsync();
    }

    public async Task MarkAttendanceAsync(Attendance attendance)
    {
        attendance.CreatedAt = DateTime.UtcNow;
        _context.Attendances.Add(attendance);
        await _context.SaveChangesAsync();
    }

    public async Task MarkBulkAttendanceAsync(IEnumerable<Attendance> attendances)
    {
        foreach (var a in attendances)
            a.CreatedAt = DateTime.UtcNow;
        _context.Attendances.AddRange(attendances);
        await _context.SaveChangesAsync();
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

    public async Task<TimeTable> CreateTimeTableEntryAsync(TimeTable entry)
    {
        entry.CreatedAt = DateTime.UtcNow;
        _context.TimeTables.Add(entry);
        await _context.SaveChangesAsync();
        return entry;
    }

    public async Task<TimeTable> UpdateTimeTableEntryAsync(TimeTable entry)
    {
        entry.UpdatedAt = DateTime.UtcNow;
        _context.TimeTables.Update(entry);
        await _context.SaveChangesAsync();
        return entry;
    }

    public async Task DeleteTimeTableEntryAsync(int id)
    {
        var entry = await _context.TimeTables.FindAsync(id);
        if (entry != null)
        {
            entry.IsDeleted = true;
            entry.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Notice>> GetNoticesAsync(int schoolId)
    {
        return await _context.Notices
            .Include(n => n.PostedBy)
            .Where(n => n.SchoolId == schoolId && !n.IsDeleted)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<Notice> CreateNoticeAsync(Notice notice)
    {
        notice.CreatedAt = DateTime.UtcNow;
        _context.Notices.Add(notice);
        await _context.SaveChangesAsync();
        return notice;
    }

    public async Task<Notice> UpdateNoticeAsync(Notice notice)
    {
        notice.UpdatedAt = DateTime.UtcNow;
        _context.Notices.Update(notice);
        await _context.SaveChangesAsync();
        return notice;
    }

    public async Task DeleteNoticeAsync(int id)
    {
        var notice = await _context.Notices.FindAsync(id);
        if (notice != null)
        {
            notice.IsDeleted = true;
            notice.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<LeaveApplication>> GetLeaveApplicationsAsync(int schoolId)
    {
        return await _context.LeaveApplications
            .Include(l => l.User)
            .Where(l => l.User.SchoolId == schoolId && !l.IsDeleted)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<LeaveApplication>> GetPendingLeaveApplicationsAsync(int schoolId)
    {
        return await _context.LeaveApplications
            .Include(l => l.User)
            .Where(l => l.User.SchoolId == schoolId && l.Status == Enums.RequestStatus.Pending && !l.IsDeleted)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();
    }

    public async Task<LeaveApplication> ApproveLeaveAsync(int leaveId, int approvedByUserId)
    {
        var leave = await _context.LeaveApplications.FindAsync(leaveId)
            ?? throw new KeyNotFoundException($"LeaveApplication with id {leaveId} not found.");
        leave.Status = Enums.RequestStatus.Approved;
        leave.ApprovedByUserId = approvedByUserId;
        leave.ApprovedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return leave;
    }

    public async Task<LeaveApplication> RejectLeaveAsync(int leaveId, int approvedByUserId, string? remarks)
    {
        var leave = await _context.LeaveApplications.FindAsync(leaveId)
            ?? throw new KeyNotFoundException($"LeaveApplication with id {leaveId} not found.");
        leave.Status = Enums.RequestStatus.Rejected;
        leave.ApprovedByUserId = approvedByUserId;
        leave.ApprovedAt = DateTime.UtcNow;
        leave.Remarks = remarks;
        await _context.SaveChangesAsync();
        return leave;
    }

    public async Task<IEnumerable<Fee>> GetFeesAsync(int schoolId, int? studentId = null)
    {
        var query = _context.Fees
            .Include(f => f.Student).ThenInclude(s => s.User)
            .Where(f => f.Student.SchoolId == schoolId && !f.IsDeleted);

        if (studentId.HasValue)
            query = query.Where(f => f.StudentId == studentId.Value);

        return await query.OrderByDescending(f => f.DueDate).ToListAsync();
    }

    public async Task<Fee> UpdateFeeStatusAsync(int feeId, string status, string? transactionId)
    {
        var fee = await _context.Fees.FindAsync(feeId)
            ?? throw new KeyNotFoundException($"Fee with id {feeId} not found.");
        fee.Status = Enum.Parse<Enums.FeeStatus>(status);
        if (fee.Status == Enums.FeeStatus.Paid)
        {
            fee.PaidAt = DateTime.UtcNow;
            fee.TransactionId = transactionId;
        }
        fee.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return fee;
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

    public async Task<IEnumerable<BusDetail>> GetBusDetailsAsync(int schoolId)
    {
        return await _context.BusDetails
            .Where(b => b.SchoolId == schoolId && !b.IsDeleted)
            .OrderBy(b => b.BusNumber)
            .ToListAsync();
    }

    public async Task<BusDetail> CreateBusDetailAsync(BusDetail bus)
    {
        bus.CreatedAt = DateTime.UtcNow;
        _context.BusDetails.Add(bus);
        await _context.SaveChangesAsync();
        return bus;
    }

    public async Task<BusDetail> UpdateBusDetailAsync(BusDetail bus)
    {
        bus.UpdatedAt = DateTime.UtcNow;
        _context.BusDetails.Update(bus);
        await _context.SaveChangesAsync();
        return bus;
    }

    public async Task DeleteBusDetailAsync(int id)
    {
        var bus = await _context.BusDetails.FindAsync(id);
        if (bus != null)
        {
            bus.IsDeleted = true;
            bus.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<BusSchedule>> GetBusSchedulesAsync(int schoolId)
    {
        return await _context.BusSchedules
            .Where(b => b.SchoolId == schoolId && !b.IsDeleted)
            .OrderBy(b => b.RouteName)
            .ToListAsync();
    }

    public async Task<BusSchedule> CreateBusScheduleAsync(BusSchedule schedule)
    {
        schedule.CreatedAt = DateTime.UtcNow;
        _context.BusSchedules.Add(schedule);
        await _context.SaveChangesAsync();
        return schedule;
    }

    public async Task<BusSchedule> UpdateBusScheduleAsync(BusSchedule schedule)
    {
        schedule.UpdatedAt = DateTime.UtcNow;
        _context.BusSchedules.Update(schedule);
        await _context.SaveChangesAsync();
        return schedule;
    }

    public async Task DeleteBusScheduleAsync(int id)
    {
        var schedule = await _context.BusSchedules.FindAsync(id);
        if (schedule != null)
        {
            schedule.IsDeleted = true;
            schedule.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<BirthdayGreeting>> GetBirthdayGreetingsAsync(int schoolId)
    {
        return await _context.BirthdayGreetings
            .Include(b => b.User)
            .Where(b => b.SchoolId == schoolId && !b.IsDeleted)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<BirthdayGreeting> CreateBirthdayGreetingAsync(BirthdayGreeting greeting)
    {
        greeting.CreatedAt = DateTime.UtcNow;
        _context.BirthdayGreetings.Add(greeting);
        await _context.SaveChangesAsync();
        return greeting;
    }

    public async Task<IEnumerable<Reminder>> GetRemindersAsync(int userId)
    {
        return await _context.Reminders
            .Where(r => r.UserId == userId && !r.IsDeleted)
            .OrderBy(r => r.ReminderDate)
            .ToListAsync();
    }

    public async Task<Reminder> CreateReminderAsync(Reminder reminder)
    {
        reminder.CreatedAt = DateTime.UtcNow;
        _context.Reminders.Add(reminder);
        await _context.SaveChangesAsync();
        return reminder;
    }

    public async Task<Reminder> CompleteReminderAsync(int id)
    {
        var reminder = await _context.Reminders.FindAsync(id);
        if (reminder != null)
        {
            reminder.IsCompleted = true;
            reminder.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        return reminder!;
    }

    public async Task<IEnumerable<Student>> GetStudentDetailsAsync(int schoolId)
    {
        return await _context.Students
            .Include(s => s.User)
            .Include(s => s.Class)
            .Include(s => s.Parent!).ThenInclude(p => p.User)
            .Where(s => s.SchoolId == schoolId && !s.IsDeleted)
            .OrderBy(s => s.User.FullName)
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

    public async Task<IEnumerable<User>> GetStaffDetailsAsync(int schoolId)
    {
        var staffRoles = new[] { Enums.Role.Principal, Enums.Role.Teacher, Enums.Role.Admin };
        return await _context.Users
            .Where(u => u.SchoolId == schoolId && staffRoles.Contains(u.Role) && !u.IsDeleted)
            .OrderBy(u => u.FullName)
            .ToListAsync();
    }

    public async Task<IEnumerable<StudentReport>> GetStudentReportsAsync(int studentId)
    {
        return await _context.StudentReports
            .Where(r => r.StudentId == studentId && !r.IsDeleted)
            .OrderByDescending(r => r.GeneratedAt)
            .ToListAsync();
    }

    public async Task<StudentReport> GenerateStudentReportAsync(StudentReport report)
    {
        report.CreatedAt = DateTime.UtcNow;
        report.GeneratedAt = DateTime.UtcNow;
        _context.StudentReports.Add(report);
        await _context.SaveChangesAsync();
        return report;
    }
}
