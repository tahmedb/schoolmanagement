using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;

namespace SchoolManagement.Domain.Entities.Teacher;

public class StudentReport : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public string ReportType { get; set; } = string.Empty;
    public string? Content { get; set; }
    public int GeneratedByUserId { get; set; }
    public User GeneratedBy { get; set; } = null!;
    public DateTime GeneratedAt { get; set; }
}
