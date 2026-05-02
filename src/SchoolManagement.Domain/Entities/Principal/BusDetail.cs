using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Principal;

public class BusDetail : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public string BusNumber { get; set; } = string.Empty;
    public string? BusModel { get; set; }
    public int Capacity { get; set; }
    public string? DriverName { get; set; }
    public string? DriverPhone { get; set; }
    public string? Route { get; set; }
    public bool IsActive { get; set; } = true;
}
