using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Accounts;

public class MonthlyReport : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetBalance { get; set; }
    public DateTime GeneratedAt { get; set; }
    public int GeneratedByUserId { get; set; }
    public User GeneratedBy { get; set; } = null!;
    public string? Notes { get; set; }
}
