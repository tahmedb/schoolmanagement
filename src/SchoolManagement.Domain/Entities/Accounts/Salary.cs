using SchoolManagement.Domain.Entities.Common;
using SchoolManagement.Domain.Entities.SuperAdmin;

namespace SchoolManagement.Domain.Entities.Accounts;

public class Salary : BaseEntity
{
    public int SchoolId { get; set; }
    public School School { get; set; } = null!;
    public int EmployeeUserId { get; set; }
    public User Employee { get; set; } = null!;
    public decimal BaseSalary { get; set; }
    public decimal? Allowances { get; set; }
    public decimal? Deductions { get; set; }
    public decimal NetSalary { get; set; }
    public DateTime SalaryMonth { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? TransactionId { get; set; }
    public string? Remarks { get; set; }
}
