using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Principal;

public class BirthdayGreeting : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string? GreetingMessage { get; set; }
    public DateTime BirthDate { get; set; }
    public bool IsSent { get; set; }
}
