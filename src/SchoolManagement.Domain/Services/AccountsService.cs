using Microsoft.EntityFrameworkCore;
using SchoolManagement.Domain.Data;
using SchoolManagement.Domain.Entities.Accounts;
using SchoolManagement.Domain.Services.Interfaces;

namespace SchoolManagement.Domain.Services;

public class AccountsService : IAccountsService
{
    private readonly AppDbContext _context;

    public AccountsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DailyExpense>> GetDailyExpensesAsync(int schoolId, DateTime? from = null, DateTime? to = null)
    {
        var query = _context.DailyExpenses
            .Include(e => e.EnteredBy)
            .Where(e => e.SchoolId == schoolId && !e.IsDeleted);

        if (from.HasValue)
            query = query.Where(e => e.ExpenseDate >= from.Value);
        if (to.HasValue)
            query = query.Where(e => e.ExpenseDate <= to.Value);

        return await query.OrderByDescending(e => e.ExpenseDate).ToListAsync();
    }

    public async Task<DailyExpense> CreateDailyExpenseAsync(DailyExpense expense)
    {
        expense.CreatedAt = DateTime.UtcNow;
        _context.DailyExpenses.Add(expense);
        await _context.SaveChangesAsync();
        return expense;
    }

    public async Task<DailyExpense> UpdateDailyExpenseAsync(DailyExpense expense)
    {
        expense.UpdatedAt = DateTime.UtcNow;
        _context.DailyExpenses.Update(expense);
        await _context.SaveChangesAsync();
        return expense;
    }

    public async Task DeleteDailyExpenseAsync(int id)
    {
        var expense = await _context.DailyExpenses.FindAsync(id);
        if (expense != null)
        {
            expense.IsDeleted = true;
            expense.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<MonthlyReport>> GetMonthlyReportsAsync(int schoolId, int? year = null)
    {
        var query = _context.MonthlyReports
            .Include(r => r.GeneratedBy)
            .Where(r => r.SchoolId == schoolId);

        if (year.HasValue)
            query = query.Where(r => r.Year == year.Value);

        return await query.OrderByDescending(r => r.Year).ThenByDescending(r => r.Month).ToListAsync();
    }

    public async Task<MonthlyReport> GenerateMonthlyReportAsync(int schoolId, int month, int year, int generatedByUserId)
    {
        var totalIncome = await _context.StudentFees
            .Where(f => f.SchoolId == schoolId && f.PaidDate != null
                && f.PaidDate.Value.Month == month && f.PaidDate.Value.Year == year)
            .SumAsync(f => (decimal?)f.PaidAmount) ?? 0;

        var totalExpenses = await _context.DailyExpenses
            .Where(e => e.SchoolId == schoolId
                && e.ExpenseDate.Month == month && e.ExpenseDate.Year == year)
            .SumAsync(e => (decimal?)e.Amount) ?? 0;

        var report = new MonthlyReport
        {
            SchoolId = schoolId,
            Month = month,
            Year = year,
            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,
            NetBalance = totalIncome - totalExpenses,
            GeneratedAt = DateTime.UtcNow,
            GeneratedByUserId = generatedByUserId,
            CreatedAt = DateTime.UtcNow
        };

        _context.MonthlyReports.Add(report);
        await _context.SaveChangesAsync();
        return report;
    }

    public async Task<IEnumerable<Salary>> GetSalariesAsync(int schoolId)
    {
        return await _context.Salaries
            .Include(s => s.Employee)
            .Where(s => s.SchoolId == schoolId && !s.IsDeleted)
            .OrderByDescending(s => s.SalaryMonth)
            .ToListAsync();
    }

    public async Task<Salary> CreateSalaryAsync(Salary salary)
    {
        salary.CreatedAt = DateTime.UtcNow;
        _context.Salaries.Add(salary);
        await _context.SaveChangesAsync();
        return salary;
    }

    public async Task<Salary> UpdateSalaryAsync(Salary salary)
    {
        salary.UpdatedAt = DateTime.UtcNow;
        _context.Salaries.Update(salary);
        await _context.SaveChangesAsync();
        return salary;
    }

    public async Task<IEnumerable<StudentFee>> GetStudentFeesAsync(int schoolId, int? studentId = null)
    {
        var query = _context.StudentFees
            .Include(f => f.Student).ThenInclude(s => s.User)
            .Where(f => f.SchoolId == schoolId && !f.IsDeleted);

        if (studentId.HasValue)
            query = query.Where(f => f.StudentId == studentId.Value);

        return await query.OrderByDescending(f => f.DueDate).ToListAsync();
    }

    public async Task<StudentFee> RecordStudentFeePaymentAsync(int feeId, decimal amount, string? transactionId)
    {
        var fee = await _context.StudentFees.FindAsync(feeId)
            ?? throw new KeyNotFoundException($"StudentFee with id {feeId} not found.");

        fee.PaidAmount += amount;
        fee.Balance = fee.Amount - fee.PaidAmount;
        fee.PaidDate = DateTime.UtcNow;
        fee.TransactionId = transactionId;
        fee.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return fee;
    }
}
