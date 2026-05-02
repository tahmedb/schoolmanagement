using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.SuperAdmin;

public class RecordManagement : BaseEntity
{
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public int RecordCount { get; set; }
    public int PerformedByUserId { get; set; }
    public User? PerformedBy { get; set; }
    public DateTime PerformedAt { get; set; }
    public string? Notes { get; set; }
}
