using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Admin;

public class DataEntryOperator : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public bool IsActive { get; set; } = true;
}
