using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Admin;

public class Configuration : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public string ConfigKey { get; set; } = string.Empty;
    public string ConfigValue { get; set; } = string.Empty;
    public string? Description { get; set; }
}
