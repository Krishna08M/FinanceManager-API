using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinanceManager.Api.Data;
using FinanceManager.Api.Models;

[Route("api/[controller]")]
[ApiController]
public class AnalysisController : ControllerBase
{
    private readonly FinanceContext _context;

    public AnalysisController(FinanceContext context)
    {
        _context = context;
    }


    // GET:api/Analysis/Budgets 
    [HttpGet("Budgets")]
    public async Task<ActionResult<IEnumerable<Budget>>> GetBudgets()
    {
        return await _context.Budgets.ToListAsync();
    }

    // POST: api/Analysis/Budgets 
    [HttpPost("Budgets")]
    public async Task<ActionResult<Budget>> PostBudget(Budget budget)
    {
        
        var existing = await _context.Budgets.FirstOrDefaultAsync(b => 
            b.Category == budget.Category && 
            b.Month == budget.Month && 
            b.Year == budget.Year);

        if (existing != null)
        {

            existing.Limit = budget.Limit;
            _context.Budgets.Update(existing);
        }
        else
        {
            
            _context.Budgets.Add(budget);
        }

        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetBudgets), new { id = budget.Id }, budget);
    }

    // GET: api/Analysis/Summary/2025/11
    [HttpGet("Summary/{year:int}/{month:int}")]
    public async Task<IActionResult> GetMonthlySummary(int year, int month)
    {

        var transactionsInMonth = await _context.Transactions
            .Where(t => t.Date.Year == year && t.Date.Month == month)
            .ToListAsync();

        var totalIncome = transactionsInMonth
            .Where(t => t.Amount > 0)
            .Sum(t => t.Amount);

        var totalExpense = transactionsInMonth
            .Where(t => t.Amount < 0)
            .Sum(t => t.Amount);

        var netBalance = totalIncome + totalExpense; 

        var expenseDays = transactionsInMonth
            .Where(t => t.Amount < 0)
            .Select(t => t.Date.Date)
            .Distinct()
            .Count();

        var averageDailyExpense = expenseDays > 0 ? (totalExpense * -1) / expenseDays : 0;
    
        var categorizedExpense = transactionsInMonth
            .Where(t => t.Amount < 0)
            .GroupBy(t => t.Category)
            .Select(g => new
            {
                Category = g.Key,
                Spent = g.Sum(t => t.Amount) * -1 
            })
            .ToList();

        var budgets = await _context.Budgets
            .Where(b => b.Year == year && b.Month == month)
            .ToDictionaryAsync(b => b.Category, b => b.Limit);

        var budgetReport = categorizedExpense.Select(exp => new
        {
            Category = exp.Category, 
            Spent = exp.Spent, 
            Limit = budgets.GetValueOrDefault(exp.Category, 0m), 
            Remaining = budgets.GetValueOrDefault(exp.Category, 0m) - exp.Spent
        }).ToList();

        return Ok(new
        {
            Month = $"{month}/{year}",
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            NetBalance = netBalance,
            AverageDailyExpense = averageDailyExpense,
            BudgetReport = budgetReport.ToList()
        });
    }
}