using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.Messaging;

public class Inbox : BaseEntity
{
    public int SenderId { get; set; }
    public User Sender { get; set; } = null!;
    public int ReceiverId { get; set; }
    public User Receiver { get; set; } = null!;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public bool HasAttachment { get; set; }
    public string? AttachmentUrl { get; set; }
}
