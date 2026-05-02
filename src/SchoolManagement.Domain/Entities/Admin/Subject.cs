using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Admin;

public class Subject : BaseEntity
{
    public string SubjectName { get; set; } = string.Empty;
    public string? SubjectCode { get; set; }
    public string? Description { get; set; }
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public bool IsActive { get; set; } = true;
}
