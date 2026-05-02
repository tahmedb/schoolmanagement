using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Principal;

public class ExamSchedule : BaseEntity
{
    public string ExamName { get; set; } = string.Empty;
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public int? ClassId { get; set; }
    public Class? Class { get; set; }
    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public DateTime ExamDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int MaxMarks { get; set; }
    public string? RoomNumber { get; set; }
}
