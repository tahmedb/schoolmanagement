using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.SuperAdmin;

public class SiteLink : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Url { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public string? TargetRole { get; set; }
}
