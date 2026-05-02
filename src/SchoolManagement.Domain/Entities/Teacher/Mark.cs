using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;

namespace SchoolManagement.Domain.Entities.Teacher;

public class Mark : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
    public string ExamName { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public int MaxMarks { get; set; }
    public int EnteredByUserId { get; set; }
    public User EnteredBy { get; set; } = null!;
}
