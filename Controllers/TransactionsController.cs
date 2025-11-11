using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinanceManager.Api.Data;
using FinanceManager.Api.Models;

[Route("api/[controller]")]
[ApiController]
public class TransactionsController : ControllerBase
{
    private readonly FinanceContext _context;

    public TransactionsController(FinanceContext context)
    {
        _context = context;
    }

    // GET: api/Transactions
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
    {
        return await _context.Transactions.ToListAsync();
    }

    // POST: api/Transactions 
    [HttpPost]
    public async Task<ActionResult<Transaction>> PostTransaction(Transaction transaction)
    {
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTransactions), new { id = transaction.Id }, transaction);
    }

    // DELETE: api/Transactions/ClearAll
    [HttpDelete("ClearAll")]
    public async Task<IActionResult> ClearAllTransactions()
    {
        var allTransactions = await _context.Transactions.ToListAsync();

        if (allTransactions.Any())
        {
            _context.Transactions.RemoveRange(allTransactions);
            await _context.SaveChangesAsync();
        }

        return NoContent(); 
    }
}