using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.SuperAdmin;

public class SiteAdmin : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public bool IsActive { get; set; } = true;
}
