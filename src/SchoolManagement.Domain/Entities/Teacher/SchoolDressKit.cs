using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Teacher;

public class SchoolDressKit : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public string KitName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? SizeOptions { get; set; }
    public bool IsAvailable { get; set; } = true;
}
