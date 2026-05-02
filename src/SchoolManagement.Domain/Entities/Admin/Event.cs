using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Admin;

public class Event : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime EventDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Location { get; set; }
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public int CreatedByUserId { get; set; }
    public User? CreatedBy { get; set; }
    public string? TargetRole { get; set; }
}
