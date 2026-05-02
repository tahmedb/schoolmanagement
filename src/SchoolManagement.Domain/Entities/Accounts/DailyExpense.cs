using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Accounts;

public class DailyExpense : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public string ExpenseCategory { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }
    public int EnteredByUserId { get; set; }
    public User EnteredBy { get; set; } = null!;
    public string? ReceiptUrl { get; set; }
}
