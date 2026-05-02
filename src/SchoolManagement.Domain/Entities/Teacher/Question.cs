using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;

namespace SchoolManagement.Domain.Entities.Teacher;

public class Question : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? AnswerText { get; set; }
    public int? AnsweredByUserId { get; set; }
    public User? AnsweredBy { get; set; }
    public DateTime? AnsweredAt { get; set; }
    public bool IsAnswered { get; set; }
}
