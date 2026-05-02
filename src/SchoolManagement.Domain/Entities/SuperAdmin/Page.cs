using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities.SuperAdmin;

public class Page : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public PageType PageType { get; set; }
    public bool IsActive { get; set; } = true;
}
