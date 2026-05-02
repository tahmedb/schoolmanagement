using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities.Principal;

public class Fee : BaseEntity
{
    public string FeeName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public DateTime DueDate { get; set; }
    public FeeStatus Status { get; set; } = FeeStatus.Unpaid;
    public DateTime? PaidAt { get; set; }
    public string? TransactionId { get; set; }
}
