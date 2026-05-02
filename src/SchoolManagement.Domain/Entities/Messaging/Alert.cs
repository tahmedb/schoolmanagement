using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities.Messaging;

public class Alert : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public AlertType AlertType { get; set; }
    public string? TargetRole { get; set; }
    public int? TargetUserId { get; set; }
    public User? TargetUser { get; set; }
    public bool IsDismissed { get; set; }
    public DateTime? DismissedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public User? CreatedBy { get; set; }
}
