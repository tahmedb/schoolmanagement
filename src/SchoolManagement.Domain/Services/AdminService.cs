using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Data;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;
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
}
