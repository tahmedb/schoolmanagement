using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.Admin;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Accounts;

public class StudentFee : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public string FeeType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? PaidDate { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal Balance { get; set; }
    public string? TransactionId { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Remarks { get; set; }
}
