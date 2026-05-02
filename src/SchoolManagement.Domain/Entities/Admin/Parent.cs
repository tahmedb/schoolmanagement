using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Admin;

public class Parent : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public string? Occupation { get; set; }
    public bool IsActive { get; set; } = true;
}
