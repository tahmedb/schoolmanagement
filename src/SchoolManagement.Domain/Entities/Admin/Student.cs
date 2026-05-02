using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities.Admin;

public class Student : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public int? ParentId { get; set; }
    public Parent? Parent { get; set; }
    public string? RollNumber { get; set; }
    public int? ClassId { get; set; }
    public Class? Class { get; set; }
    public DateTime? AdmissionDate { get; set; }
    public bool IsActive { get; set; } = true;
}
