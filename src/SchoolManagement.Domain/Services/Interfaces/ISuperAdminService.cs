using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Messaging;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Services.Interfaces;

public interface ISuperAdminService
{
    Task<IEnumerable<SiteMenu>> GetAllMenusAsync();
    Task<SiteMenu> GetMenuByIdAsync(int id);
    Task<SiteMenu> CreateMenuAsync(SiteMenu menu);
    Task<SiteMenu> UpdateMenuAsync(SiteMenu menu);
    Task DeleteMenuAsync(int id);

    Task<IEnumerable<SiteLink>> GetAllLinksAsync();
    Task<SiteLink> GetLinkByIdAsync(int id);
    Task<SiteLink> CreateLinkAsync(SiteLink link);
    Task<SiteLink> UpdateLinkAsync(SiteLink link);
    Task DeleteLinkAsync(int id);

    Task<Page> GetWelcomePageAsync();
    Task<Page> GetLoggerHomePageAsync();
    Task<Page> CreateOrUpdatePageAsync(Page page);

    Task<IEnumerable<School>> GetAllSchoolsAsync();
    Task<School> GetSchoolByIdAsync(int id);
    Task<School> AddSchoolAsync(School school);
    Task<School> UpdateSchoolAsync(School school);
    Task DeleteSchoolAsync(int id);

    Task<SiteAdmin> AssignSiteAdminAsync(SiteAdmin siteAdmin);
    Task<IEnumerable<SiteAdmin>> GetSiteAdminsBySchoolAsync(int schoolId);
    Task RemoveSiteAdminAsync(int id);

    Task<IEnumerable<CollegeRequest>> GetAllRequestsAsync();
    Task<IEnumerable<CollegeRequest>> GetPendingRequestsAsync();
    Task<CollegeRequest> ApproveRequestAsync(int requestId, int reviewerId);
    Task<CollegeRequest> RejectRequestAsync(int requestId, int reviewerId, string reason);
    Task<CollegeRequest> CreateRequestAsync(CollegeRequest request);

    Task<IEnumerable<SiteUsage>> GetSiteUsageAsync(DateTime? from, DateTime? to);
    Task<SiteUsage> RecordUsageAsync(SiteUsage usage);

    Task<IEnumerable<RecordManagement>> GetRecordLogsAsync();
    Task<RecordManagement> CreateRecordLogAsync(RecordManagement log);

    Task<Quota> SetQuotaAsync(Quota quota);
    Task<Quota> GetQuotaBySchoolAsync(int schoolId);
    Task<IEnumerable<Quota>> GetAllQuotasAsync();

    Task SendMessageAsync(Inbox message);
    Task<IEnumerable<Inbox>> GetInboxAsync(int userId);
    Task<IEnumerable<Inbox>> GetSentMessagesAsync(int userId);
    Task MarkMessageAsReadAsync(int messageId);
    Task DeleteMessageAsync(int messageId);

    Task<IEnumerable<Alert>> GetAlertsAsync(int? userId = null);
    Task<Alert> CreateAlertAsync(Alert alert);
    Task DismissAlertAsync(int alertId);

    Task<IEnumerable<Feedback>> GetFeedbackAsync();
    Task<Feedback> CreateFeedbackAsync(Feedback feedback);
    Task ResolveFeedbackAsync(int feedbackId, int resolvedByUserId, string? notes);

    Task<int> GetDashboardSummaryAsync();
}
