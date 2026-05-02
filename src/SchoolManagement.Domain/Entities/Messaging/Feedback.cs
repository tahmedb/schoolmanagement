using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.Messaging;

public class Feedback : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int Rating { get; set; }
    public bool IsResolved { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public int? ResolvedByUserId { get; set; }
    public User? ResolvedBy { get; set; }
    public string? ResolutionNotes { get; set; }
}
