using SchoolManagement.Domain.Entities.SuperAdmin;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities.Common;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public Gender Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public Role Role { get; set; }
    public int? SchoolId { get; set; }
    public School? School { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public string? ProfileImageUrl { get; set; }
}
