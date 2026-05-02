using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Teacher;

public class Holiday : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public string HolidayName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string? Description { get; set; }
}
