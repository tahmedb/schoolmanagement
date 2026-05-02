using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;

namespace SchoolManagement.Domain.Entities.Principal;

public class Assignment : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public int PostedByUserId { get; set; }
    public User PostedBy { get; set; } = null!;
    public DateTime DueDate { get; set; }
    public string? AttachmentUrl { get; set; }
    public int MaxMarks { get; set; }
}
