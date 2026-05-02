using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Principal;

public class TimeTable : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public int? ClassId { get; set; }
    public Class? Class { get; set; }
    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public int? TeacherId { get; set; }
    public User? Teacher { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string? RoomNumber { get; set; }
}
