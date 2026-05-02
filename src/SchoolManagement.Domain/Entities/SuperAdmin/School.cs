using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.SuperAdmin;

public class School : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? LogoUrl { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<SiteAdmin> SiteAdmins { get; set; } = new List<SiteAdmin>();
    public ICollection<CollegeRequest> CollegeRequests { get; set; } = new List<CollegeRequest>();
    public ICollection<Quota> Quotas { get; set; } = new List<Quota>();
}
