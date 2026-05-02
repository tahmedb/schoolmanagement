using SchoolManagement.Domain.Entities.Common;

namespace SchoolManagement.Domain.Entities.SuperAdmin;

public class SiteMenu : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Url { get; set; }
    public int DisplayOrder { get; set; }
    public int? ParentMenuId { get; set; }
    public SiteMenu? ParentMenu { get; set; }
    public string? Icon { get; set; }
    public bool IsActive { get; set; } = true;
    public string? TargetRole { get; set; }

    public ICollection<SiteMenu> ChildMenus { get; set; } = new List<SiteMenu>();
}
