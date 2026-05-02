using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;

namespace SchoolManagement.Domain.Entities.Principal;

public class Attendance : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public DateTime Date { get; set; }
    public bool IsPresent { get; set; }
    public string? Remarks { get; set; }
    public int? MarkedByUserId { get; set; }
    public User? MarkedBy { get; set; }
}
