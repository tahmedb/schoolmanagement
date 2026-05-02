using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Admin;

public class AboutCollege : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public string? Mission { get; set; }
    public string? Vision { get; set; }
    public string? History { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
}
