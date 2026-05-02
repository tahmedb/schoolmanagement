using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.Admin;

public class UserLog : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Action { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; }
}
