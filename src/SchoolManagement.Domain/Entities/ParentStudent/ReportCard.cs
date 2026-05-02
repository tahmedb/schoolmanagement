using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;

namespace SchoolManagement.Domain.Entities.ParentStudent;

public class ReportCard : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public string ExamName { get; set; } = string.Empty;
    public string? Term { get; set; }
    public int TotalMarks { get; set; }
    public int ObtainedMarks { get; set; }
    public decimal Percentage { get; set; }
    public string? Grade { get; set; }
    public string? Remarks { get; set; }
    public int GeneratedByUserId { get; set; }
    public User GeneratedBy { get; set; } = null!;
    public DateTime GeneratedAt { get; set; }
}
