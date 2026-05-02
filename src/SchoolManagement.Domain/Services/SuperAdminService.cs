using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Data;
using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Messaging;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Domain.Services;

public class SuperAdminService : ISuperAdminService
{
    private readonly AppDbContext _context;

    public SuperAdminService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SiteMenu>> GetAllMenusAsync()
    {
        return await _context.SiteMenus.OrderBy(m => m.DisplayOrder).ToListAsync();
    }

    public async Task<SiteMenu> GetMenuByIdAsync(int id)
    {
        return await _context.SiteMenus.FindAsync(id) ?? throw new KeyNotFoundException($"SiteMenu with id {id} not found.");
    }

    public async Task<SiteMenu> CreateMenuAsync(SiteMenu menu)
    {
        menu.CreatedAt = DateTime.UtcNow;
        _context.SiteMenus.Add(menu);
        await _context.SaveChangesAsync();
        return menu;
    }

    public async Task<SiteMenu> UpdateMenuAsync(SiteMenu menu)
    {
        menu.UpdatedAt = DateTime.UtcNow;
        _context.SiteMenus.Update(menu);
        await _context.SaveChangesAsync();
        return menu;
    }

    public async Task DeleteMenuAsync(int id)
    {
        var menu = await _context.SiteMenus.FindAsync(id);
        if (menu != null)
        {
            menu.IsDeleted = true;
            menu.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<SiteLink>> GetAllLinksAsync()
    {
        return await _context.SiteLinks.OrderBy(l => l.DisplayOrder).ToListAsync();
    }

    public async Task<SiteLink> GetLinkByIdAsync(int id)
    {
        return await _context.SiteLinks.FindAsync(id) ?? throw new KeyNotFoundException($"SiteLink with id {id} not found.");
    }

    public async Task<SiteLink> CreateLinkAsync(SiteLink link)
    {
        link.CreatedAt = DateTime.UtcNow;
        _context.SiteLinks.Add(link);
        await _context.SaveChangesAsync();
        return link;
    }

    public async Task<SiteLink> UpdateLinkAsync(SiteLink link)
    {
        link.UpdatedAt = DateTime.UtcNow;
        _context.SiteLinks.Update(link);
        await _context.SaveChangesAsync();
        return link;
    }

    public async Task DeleteLinkAsync(int id)
    {
        var link = await _context.SiteLinks.FindAsync(id);
        if (link != null)
        {
            link.IsDeleted = true;
            link.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Page> GetWelcomePageAsync()
    {
        return await _context.Pages.FirstOrDefaultAsync(p => p.PageType == Enums.PageType.WelcomePage && p.IsActive)
               ?? new Page { Title = "Welcome", PageType = Enums.PageType.WelcomePage };
    }

    public async Task<Page> GetLoggerHomePageAsync()
    {
        return await _context.Pages.FirstOrDefaultAsync(p => p.PageType == Enums.PageType.LoggerHomePage && p.IsActive)
               ?? new Page { Title = "Logger Home", PageType = Enums.PageType.LoggerHomePage };
    }

    public async Task<Page> CreateOrUpdatePageAsync(Page page)
    {
        var existing = await _context.Pages.FirstOrDefaultAsync(p => p.PageType == page.PageType);
        if (existing != null)
        {
            existing.Title = page.Title;
            existing.Content = page.Content;
            existing.IsActive = page.IsActive;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            page.CreatedAt = DateTime.UtcNow;
            _context.Pages.Add(page);
        }
        await _context.SaveChangesAsync();
        return page;
    }

    public async Task<IEnumerable<School>> GetAllSchoolsAsync()
    {
        return await _context.Schools.Where(s => s.IsActive).ToListAsync();
    }

    public async Task<School> GetSchoolByIdAsync(int id)
    {
        return await _context.Schools.FindAsync(id) ?? throw new KeyNotFoundException($"School with id {id} not found.");
    }

    public async Task<School> AddSchoolAsync(School school)
    {
        school.CreatedAt = DateTime.UtcNow;
        _context.Schools.Add(school);
        await _context.SaveChangesAsync();
        return school;
    }

    public async Task<School> UpdateSchoolAsync(School school)
    {
        school.UpdatedAt = DateTime.UtcNow;
        _context.Schools.Update(school);
        await _context.SaveChangesAsync();
        return school;
    }

    public async Task DeleteSchoolAsync(int id)
    {
        var school = await _context.Schools.FindAsync(id);
        if (school != null)
        {
            school.IsDeleted = true;
            school.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<SiteAdmin> AssignSiteAdminAsync(SiteAdmin siteAdmin)
    {
        siteAdmin.CreatedAt = DateTime.UtcNow;
        _context.SiteAdmins.Add(siteAdmin);
        await _context.SaveChangesAsync();
        return siteAdmin;
    }

    public async Task<IEnumerable<SiteAdmin>> GetSiteAdminsBySchoolAsync(int schoolId)
    {
        return await _context.SiteAdmins
            .Include(sa => sa.User)
            .Where(sa => sa.SchoolId == schoolId && sa.IsActive)
            .ToListAsync();
    }

    public async Task RemoveSiteAdminAsync(int id)
    {
        var sa = await _context.SiteAdmins.FindAsync(id);
        if (sa != null)
        {
            sa.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<CollegeRequest>> GetAllRequestsAsync()
    {
        return await _context.CollegeRequests.OrderByDescending(r => r.CreatedAt).ToListAsync();
    }

    public async Task<IEnumerable<CollegeRequest>> GetPendingRequestsAsync()
    {
        return await _context.CollegeRequests
            .Where(r => r.Status == Enums.RequestStatus.Pending)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<CollegeRequest> ApproveRequestAsync(int requestId, int reviewerId)
    {
        var request = await _context.CollegeRequests.FindAsync(requestId)
            ?? throw new KeyNotFoundException($"CollegeRequest with id {requestId} not found.");

        request.Status = Enums.RequestStatus.Approved;
        request.ReviewedByUserId = reviewerId;
        request.ReviewedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<CollegeRequest> RejectRequestAsync(int requestId, int reviewerId, string reason)
    {
        var request = await _context.CollegeRequests.FindAsync(requestId)
            ?? throw new KeyNotFoundException($"CollegeRequest with id {requestId} not found.");

        request.Status = Enums.RequestStatus.Rejected;
        request.ReviewedByUserId = reviewerId;
        request.ReviewedAt = DateTime.UtcNow;
        request.ReviewNotes = reason;
        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<CollegeRequest> CreateRequestAsync(CollegeRequest request)
    {
        request.CreatedAt = DateTime.UtcNow;
        request.Status = Enums.RequestStatus.Pending;
        _context.CollegeRequests.Add(request);
        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<IEnumerable<SiteUsage>> GetSiteUsageAsync(DateTime? from, DateTime? to)
    {
        var query = _context.SiteUsages.AsQueryable();
        if (from.HasValue)
            query = query.Where(u => u.DateRecorded >= from.Value);
        if (to.HasValue)
            query = query.Where(u => u.DateRecorded <= to.Value);
        return await query.OrderByDescending(u => u.DateRecorded).ToListAsync();
    }

    public async Task<SiteUsage> RecordUsageAsync(SiteUsage usage)
    {
        usage.CreatedAt = DateTime.UtcNow;
        _context.SiteUsages.Add(usage);
        await _context.SaveChangesAsync();
        return usage;
    }

    public async Task<IEnumerable<RecordManagement>> GetRecordLogsAsync()
    {
        return await _context.RecordManagements.OrderByDescending(r => r.PerformedAt).ToListAsync();
    }

    public async Task<RecordManagement> CreateRecordLogAsync(RecordManagement log)
    {
        log.PerformedAt = DateTime.UtcNow;
        log.CreatedAt = DateTime.UtcNow;
        _context.RecordManagements.Add(log);
        await _context.SaveChangesAsync();
        return log;
    }

    public async Task<Quota> SetQuotaAsync(Quota quota)
    {
        var existing = await _context.Quotas.FirstOrDefaultAsync(q => q.SchoolId == quota.SchoolId);
        if (existing != null)
        {
            existing.MaxUsers = quota.MaxUsers;
            existing.MaxStorageGb = quota.MaxStorageGb;
            existing.MaxAdmins = quota.MaxAdmins;
            existing.MaxTeachers = quota.MaxTeachers;
            existing.MaxStudents = quota.MaxStudents;
            existing.DefinedByUserId = quota.DefinedByUserId;
            existing.DefinedAt = DateTime.UtcNow;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            quota.DefinedAt = DateTime.UtcNow;
            quota.CreatedAt = DateTime.UtcNow;
            _context.Quotas.Add(quota);
        }
        await _context.SaveChangesAsync();
        return quota;
    }

    public async Task<Quota> GetQuotaBySchoolAsync(int schoolId)
    {
        return await _context.Quotas.FirstOrDefaultAsync(q => q.SchoolId == schoolId)
               ?? throw new KeyNotFoundException($"Quota for school {schoolId} not found.");
    }

    public async Task<IEnumerable<Quota>> GetAllQuotasAsync()
    {
        return await _context.Quotas.Include(q => q.School).ToListAsync();
    }

    public async Task SendMessageAsync(Inbox message)
    {
        message.CreatedAt = DateTime.UtcNow;
        _context.Inboxes.Add(message);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Inbox>> GetInboxAsync(int userId)
    {
        return await _context.Inboxes
            .Include(m => m.Sender)
            .Where(m => m.ReceiverId == userId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Inbox>> GetSentMessagesAsync(int userId)
    {
        return await _context.Inboxes
            .Include(m => m.Receiver)
            .Where(m => m.SenderId == userId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task MarkMessageAsReadAsync(int messageId)
    {
        var msg = await _context.Inboxes.FindAsync(messageId);
        if (msg != null)
        {
            msg.IsRead = true;
            msg.ReadAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteMessageAsync(int messageId)
    {
        var msg = await _context.Inboxes.FindAsync(messageId);
        if (msg != null)
        {
            msg.IsDeleted = true;
            msg.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Alert>> GetAlertsAsync(int? userId = null)
    {
        var query = _context.Alerts.AsQueryable();
        if (userId.HasValue)
            query = query.Where(a => a.TargetUserId == userId || a.TargetUserId == null);
        return await query.OrderByDescending(a => a.CreatedAt).ToListAsync();
    }

    public async Task<Alert> CreateAlertAsync(Alert alert)
    {
        alert.CreatedAt = DateTime.UtcNow;
        _context.Alerts.Add(alert);
        await _context.SaveChangesAsync();
        return alert;
    }

    public async Task DismissAlertAsync(int alertId)
    {
        var alert = await _context.Alerts.FindAsync(alertId);
        if (alert != null)
        {
            alert.IsDismissed = true;
            alert.DismissedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Feedback>> GetFeedbackAsync()
    {
        return await _context.Feedbacks.OrderByDescending(f => f.CreatedAt).ToListAsync();
    }

    public async Task<Feedback> CreateFeedbackAsync(Feedback feedback)
    {
        feedback.CreatedAt = DateTime.UtcNow;
        _context.Feedbacks.Add(feedback);
        await _context.SaveChangesAsync();
        return feedback;
    }

    public async Task ResolveFeedbackAsync(int feedbackId, int resolvedByUserId, string? notes)
    {
        var feedback = await _context.Feedbacks.FindAsync(feedbackId)
            ?? throw new KeyNotFoundException($"Feedback with id {feedbackId} not found.");
        feedback.IsResolved = true;
        feedback.ResolvedAt = DateTime.UtcNow;
        feedback.ResolvedByUserId = resolvedByUserId;
        feedback.ResolutionNotes = notes;
        await _context.SaveChangesAsync();
    }

    public async Task<int> GetDashboardSummaryAsync()
    {
        return await _context.Schools.CountAsync();
    }
}
