using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.SuperAdmin;

public class Quota : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public int MaxUsers { get; set; }
    public int MaxStorageGb { get; set; }
    public int MaxAdmins { get; set; }
    public int MaxTeachers { get; set; }
    public int MaxStudents { get; set; }
    public int DefinedByUserId { get; set; }
    public User? DefinedBy { get; set; }
    public DateTime DefinedAt { get; set; } = DateTime.UtcNow;
}
