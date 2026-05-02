using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Teacher;

public class Library : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public string? LibraryName { get; set; }
    public string? LibrarianName { get; set; }
    public string? ContactPhone { get; set; }
    public string? Location { get; set; }
    public TimeSpan? OpenTime { get; set; }
    public TimeSpan? CloseTime { get; set; }
}
