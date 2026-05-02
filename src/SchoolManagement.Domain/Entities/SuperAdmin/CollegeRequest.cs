using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities.SuperAdmin;

public class CollegeRequest : BaseEntity
{
    public string SchoolName { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.Pending;
    public int? ReviewedByUserId { get; set; }
    public User? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNotes { get; set; }
    public int? SchoolId { get; set; }
    public School? School { get; set; }
}
