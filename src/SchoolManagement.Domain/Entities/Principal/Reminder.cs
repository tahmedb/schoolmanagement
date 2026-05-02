using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.Principal;

public class Reminder : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ReminderDate { get; set; }
    public bool IsCompleted { get; set; }
}
