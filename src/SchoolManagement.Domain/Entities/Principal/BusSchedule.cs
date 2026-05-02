using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Principal;

public class BusSchedule : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public string RouteName { get; set; } = string.Empty;
    public TimeSpan PickupTime { get; set; }
    public TimeSpan DropTime { get; set; }
    public string? DriverName { get; set; }
    public string? DriverPhone { get; set; }
}
