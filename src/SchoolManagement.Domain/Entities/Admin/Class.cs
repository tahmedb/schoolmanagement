using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Admin;

public class Class : BaseEntity
{
    public string ClassName { get; set; } = string.Empty;
    public string? Section { get; set; }
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public int? ClassTeacherUserId { get; set; }
    public User? ClassTeacher { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Student> Students { get; set; } = new List<Student>();
}
