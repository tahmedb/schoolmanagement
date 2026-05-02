using SchoolManagement.Domain.Entities.Accounts;

namespace SchoolManagement.Domain.Services.Interfaces;

public interface IAccountsService
{
    Task<IEnumerable<DailyExpense>> GetDailyExpensesAsync(int schoolId, DateTime? from = null, DateTime? to = null);
    Task<DailyExpense> CreateDailyExpenseAsync(DailyExpense expense);
    Task<DailyExpense> UpdateDailyExpenseAsync(DailyExpense expense);
    Task DeleteDailyExpenseAsync(int id);

    Task<IEnumerable<MonthlyReport>> GetMonthlyReportsAsync(int schoolId, int? year = null);
    Task<MonthlyReport> GenerateMonthlyReportAsync(int schoolId, int month, int year, int generatedByUserId);

    Task<IEnumerable<Salary>> GetSalariesAsync(int schoolId);
    Task<Salary> CreateSalaryAsync(Salary salary);
    Task<Salary> UpdateSalaryAsync(Salary salary);

    Task<IEnumerable<StudentFee>> GetStudentFeesAsync(int schoolId, int? studentId = null);
    Task<StudentFee> RecordStudentFeePaymentAsync(int feeId, decimal amount, string? transactionId);
}
