using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;

namespace SchoolManagement.Domain.Entities.Teacher;

public class TutorialNote : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public int? ClassId { get; set; }
    public Class? Class { get; set; }
    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public int PostedByUserId { get; set; }
    public User PostedBy { get; set; } = null!;
    public string? AttachmentUrl { get; set; }
}
