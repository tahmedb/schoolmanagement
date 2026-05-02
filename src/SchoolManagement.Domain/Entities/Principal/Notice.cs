using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Principal;

public class Notice : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public int PostedByUserId { get; set; }
    public User PostedBy { get; set; } = null!;
    public DateTime? ExpiryDate { get; set; }
    public string? TargetRole { get; set; }
    public string? AttachmentUrl { get; set; }
}
