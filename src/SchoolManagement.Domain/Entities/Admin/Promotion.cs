using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.Admin;

public class Promotion : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int FromClassId { get; set; }
    public Class FromClass { get; set; } = null!;
    public int ToClassId { get; set; }
    public Class ToClass { get; set; } = null!;
    public string AcademicYear { get; set; } = string.Empty;
    public string Status { get; set; } = "Promoted";
    public string? Remarks { get; set; }
    public int PromotedByUserId { get; set; }
    public User PromotedBy { get; set; } = null!;
    public DateTime PromotedAt { get; set; }
}
