using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.SuperAdmin;

public class SiteUsage : BaseEntity
{
    public int? SchoolId { get; set; }
    public School? School { get; set; }
    public int PageVisits { get; set; }
    public int UniqueUsers { get; set; }
    public int TotalRequests { get; set; }
    public DateTime DateRecorded { get; set; }
    public string? PagePath { get; set; }
}
