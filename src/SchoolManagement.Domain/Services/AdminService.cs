using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Data;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Principal;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Entities.Teacher;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Domain.Services;

public class AdminService : IAdminService
{
    private readonly AppDbContext _context;

    public AdminService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetUsersBySchoolAsync(int schoolId)
    {
        return await _context.Users
            .Where(u => u.SchoolId == schoolId && !u.IsDeleted)
            .OrderBy(u => u.FullName)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> GetUsersBySchoolAndRoleAsync(int schoolId, string role)
    {
        return await _context.Users
            .Where(u => u.SchoolId == schoolId && u.Role.ToString() == role && !u.IsDeleted)
            .OrderBy(u => u.FullName)
            .ToListAsync();
    }

    public async Task<User> CreateUserAsync(User user, string password)
    {
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        user.CreatedAt = DateTime.UtcNow;
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateUserAsync(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task ToggleUserActiveAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            user.IsActive = !user.IsActive;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Class>> GetClassesAsync(int schoolId)
    {
        return await _context.Classes
            .Where(c => c.SchoolId == schoolId && !c.IsDeleted)
            .OrderBy(c => c.ClassName)
            .ToListAsync();
    }

    public async Task<Class> CreateClassAsync(Class cls)
    {
        cls.CreatedAt = DateTime.UtcNow;
        _context.Classes.Add(cls);
        await _context.SaveChangesAsync();
        return cls;
    }

    public async Task<Class> UpdateClassAsync(Class cls)
    {
        cls.UpdatedAt = DateTime.UtcNow;
        _context.Classes.Update(cls);
        await _context.SaveChangesAsync();
        return cls;
    }

    public async Task DeleteClassAsync(int id)
    {
        var cls = await _context.Classes.FindAsync(id);
        if (cls != null)
        {
            cls.IsDeleted = true;
            cls.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Subject>> GetSubjectsAsync(int schoolId)
    {
        return await _context.Subjects
            .Where(s => s.SchoolId == schoolId && !s.IsDeleted)
            .OrderBy(s => s.SubjectName)
            .ToListAsync();
    }

    public async Task<Subject> CreateSubjectAsync(Subject subject)
    {
        subject.CreatedAt = DateTime.UtcNow;
        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync();
        return subject;
    }

    public async Task<Subject> UpdateSubjectAsync(Subject subject)
    {
        subject.UpdatedAt = DateTime.UtcNow;
        _context.Subjects.Update(subject);
        await _context.SaveChangesAsync();
        return subject;
    }

    public async Task DeleteSubjectAsync(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);
        if (subject != null)
        {
            subject.IsDeleted = true;
            subject.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Event>> GetEventsAsync(int schoolId)
    {
        return await _context.Events
            .Where(e => e.SchoolId == schoolId && !e.IsDeleted)
            .OrderByDescending(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<Event> CreateEventAsync(Event evt)
    {
        evt.CreatedAt = DateTime.UtcNow;
        _context.Events.Add(evt);
        await _context.SaveChangesAsync();
        return evt;
    }

    public async Task<Event> UpdateEventAsync(Event evt)
    {
        evt.UpdatedAt = DateTime.UtcNow;
        _context.Events.Update(evt);
        await _context.SaveChangesAsync();
        return evt;
    }

    public async Task DeleteEventAsync(int id)
    {
        var evt = await _context.Events.FindAsync(id);
        if (evt != null)
        {
            evt.IsDeleted = true;
            evt.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<News>> GetNewsAsync(int schoolId)
    {
        return await _context.News
            .Where(n => n.SchoolId == schoolId && !n.IsDeleted)
            .OrderByDescending(n => n.PublishedAt ?? n.CreatedAt)
            .ToListAsync();
    }

    public async Task<News> CreateNewsAsync(News news)
    {
        news.CreatedAt = DateTime.UtcNow;
        news.PublishedAt = DateTime.UtcNow;
        _context.News.Add(news);
        await _context.SaveChangesAsync();
        return news;
    }

    public async Task<News> UpdateNewsAsync(News news)
    {
        news.UpdatedAt = DateTime.UtcNow;
        _context.News.Update(news);
        await _context.SaveChangesAsync();
        return news;
    }

    public async Task DeleteNewsAsync(int id)
    {
        var news = await _context.News.FindAsync(id);
        if (news != null)
        {
            news.IsDeleted = true;
            news.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Student>> GetStudentsBySchoolAsync(int schoolId)
    {
        return await _context.Students
            .Include(s => s.User)
            .Include(s => s.Class)
            .Where(s => s.SchoolId == schoolId && !s.IsDeleted)
            .OrderBy(s => s.User.FullName)
            .ToListAsync();
    }

    public async Task<Student> CreateStudentAsync(Student student)
    {
        student.CreatedAt = DateTime.UtcNow;
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<IEnumerable<Teacher>> GetTeachersBySchoolAsync(int schoolId)
    {
        return await _context.Teachers
            .Include(t => t.User)
            .Where(t => t.SchoolId == schoolId && !t.IsDeleted)
            .OrderBy(t => t.User.FullName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Parent>> GetParentsBySchoolAsync(int schoolId)
    {
        return await _context.Parents
            .Include(p => p.User)
            .Where(p => p.SchoolId == schoolId && !p.IsDeleted)
            .OrderBy(p => p.User.FullName)
            .ToListAsync();
    }

    public async Task<AboutCollege?> GetAboutCollegeAsync(int schoolId)
    {
        return await _context.AboutColleges
            .FirstOrDefaultAsync(a => a.SchoolId == schoolId && !a.IsDeleted);
    }

    public async Task<AboutCollege> SaveAboutCollegeAsync(AboutCollege about)
    {
        var existing = await _context.AboutColleges
            .FirstOrDefaultAsync(a => a.SchoolId == about.SchoolId && !a.IsDeleted);
        if (existing != null)
        {
            existing.Mission = about.Mission;
            existing.Vision = about.Vision;
            existing.History = about.History;
            existing.Description = about.Description;
            existing.ImageUrl = about.ImageUrl;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            about.CreatedAt = DateTime.UtcNow;
            _context.AboutColleges.Add(about);
        }
        await _context.SaveChangesAsync();
        return existing ?? about;
    }

    public async Task<IEnumerable<Configuration>> GetConfigurationsAsync(int schoolId)
    {
        return await _context.Configurations
            .Where(c => c.SchoolId == schoolId && !c.IsDeleted)
            .OrderBy(c => c.ConfigKey)
            .ToListAsync();
    }

    public async Task<Configuration> CreateConfigurationAsync(Configuration config)
    {
        config.CreatedAt = DateTime.UtcNow;
        _context.Configurations.Add(config);
        await _context.SaveChangesAsync();
        return config;
    }

    public async Task<Configuration> UpdateConfigurationAsync(Configuration config)
    {
        config.UpdatedAt = DateTime.UtcNow;
        _context.Configurations.Update(config);
        await _context.SaveChangesAsync();
        return config;
    }

    public async Task DeleteConfigurationAsync(int id)
    {
        var config = await _context.Configurations.FindAsync(id);
        if (config != null)
        {
            config.IsDeleted = true;
            config.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<UserLog>> GetUserLogsAsync(int schoolId)
    {
        return await _context.UserLogs
            .Include(l => l.User)
            .Where(l => l.User.SchoolId == schoolId && !l.IsDeleted)
            .OrderByDescending(l => l.Timestamp)
            .ToListAsync();
    }

    public async Task<IEnumerable<DataEntryOperator>> GetDataEntryOperatorsAsync(int schoolId)
    {
        return await _context.DataEntryOperators
            .Include(d => d.User)
            .Where(d => d.SchoolId == schoolId && !d.IsDeleted)
            .ToListAsync();
    }

    public async Task<DataEntryOperator> CreateDataEntryOperatorAsync(DataEntryOperator op)
    {
        op.CreatedAt = DateTime.UtcNow;
        _context.DataEntryOperators.Add(op);
        await _context.SaveChangesAsync();
        return op;
    }

    public async Task DeleteDataEntryOperatorAsync(int id)
    {
        var op = await _context.DataEntryOperators.FindAsync(id);
        if (op != null)
        {
            op.IsDeleted = true;
            op.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Librarian>> GetLibrariansAsync(int schoolId)
    {
        return await _context.Librarians
            .Include(l => l.User)
            .Where(l => l.SchoolId == schoolId && !l.IsDeleted)
            .ToListAsync();
    }

    public async Task<Librarian> CreateLibrarianAsync(Librarian lib)
    {
        lib.CreatedAt = DateTime.UtcNow;
        _context.Librarians.Add(lib);
        await _context.SaveChangesAsync();
        return lib;
    }

    public async Task DeleteLibrarianAsync(int id)
    {
        var lib = await _context.Librarians.FindAsync(id);
        if (lib != null)
        {
            lib.IsDeleted = true;
            lib.UpdatedAt = DateTime.UtcNow;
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

    public async Task<IEnumerable<Holiday>> GetHolidaysAsync(int schoolId)
    {
        return await _context.Holidays
            .Where(h => h.SchoolId == schoolId && !h.IsDeleted)
            .OrderBy(h => h.Date)
            .ToListAsync();
    }

    public async Task<Holiday> CreateHolidayAsync(Holiday holiday)
    {
        holiday.CreatedAt = DateTime.UtcNow;
        _context.Holidays.Add(holiday);
        await _context.SaveChangesAsync();
        return holiday;
    }

    public async Task<Holiday> UpdateHolidayAsync(Holiday holiday)
    {
        holiday.UpdatedAt = DateTime.UtcNow;
        _context.Holidays.Update(holiday);
        await _context.SaveChangesAsync();
        return holiday;
    }

    public async Task DeleteHolidayAsync(int id)
    {
        var holiday = await _context.Holidays.FindAsync(id);
        if (holiday != null)
        {
            holiday.IsDeleted = true;
            holiday.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Promotion>> GetPromotionsAsync(int schoolId)
    {
        return await _context.Promotions
            .Include(p => p.Student).ThenInclude(s => s.User)
            .Include(p => p.FromClass)
            .Include(p => p.ToClass)
            .Include(p => p.PromotedBy)
            .Where(p => p.Student.SchoolId == schoolId && !p.IsDeleted)
            .OrderByDescending(p => p.PromotedAt)
            .ToListAsync();
    }

    public async Task<Promotion> CreatePromotionAsync(Promotion promotion)
    {
        promotion.CreatedAt = DateTime.UtcNow;
        promotion.PromotedAt = DateTime.UtcNow;
        _context.Promotions.Add(promotion);
        await _context.SaveChangesAsync();
        return promotion;
    }

    public async Task<Promotion> UpdatePromotionAsync(Promotion promotion)
    {
        promotion.UpdatedAt = DateTime.UtcNow;
        _context.Promotions.Update(promotion);
        await _context.SaveChangesAsync();
        return promotion;
    }

    public async Task DeletePromotionAsync(int id)
    {
        var promotion = await _context.Promotions.FindAsync(id);
        if (promotion != null)
        {
            promotion.IsDeleted = true;
            promotion.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}
