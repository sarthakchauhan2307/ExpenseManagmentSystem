using ExpenseManagmentSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        #region configuration
        private readonly Models.ExpenseManagementSystemContext _context;
        public ExpenseController(Models.ExpenseManagementSystemContext context)
        {
            _context = context;
        }
        #endregion

        #region getall
        [HttpGet]
        public async Task<IActionResult> GetAllExpenses()
        {
            var expenses = await _context.Expenses
                .Include(e => e.Category)
                .Include(e => e.User)
                .Select(e => new
                {
                    e.ExpenseId,
                    e.Amount,
                    e.Description,
                    e.ExpenseDate,
                    e.AttachmentPath,
                    e.Created,
                    e.Modified,
                    CategoryName = e.Category.CategoryName,
                    UserName = e.User.UserName
                })
                .ToListAsync();
            return Ok(expenses);
        }
        #endregion

        #region addexpense
        [HttpPost]
        public async Task<IActionResult> AddExpense(Expense expense)
        {
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
            return Ok(expense);
        }
        #endregion

        #region getbyid
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExpenseById(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null)
            {
                return NotFound();
            }
            return Ok(expense);
        }
        #endregion

        #region update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Expense expense)
        {
            var existingExpense = await _context.Expenses.FindAsync(id);
            if (existingExpense == null)
            {
                return NotFound();
            }
            existingExpense.Amount = expense.Amount;
            existingExpense.Modified = expense.Modified;
            existingExpense.CategoryId = expense.CategoryId;
            existingExpense.Description = expense.Description;
            await _context.SaveChangesAsync();
            return Ok(existingExpense);
        }
        #endregion

        #region delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null)
            {
                return NotFound();
            }
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
            return Ok();
        }
        #endregion

        #region getexpenseBycategory
        [HttpGet("ByCategory/{categoryId}")]
        public async Task<IActionResult> GetExpensesByCategory(int categoryId)
        {
            var expenses = await _context.Expenses
                .Where(e => e.CategoryId == categoryId)
                .Include(e => e.Category)
                .Include(e => e.User)
                .Select(e => new
                {
                    e.ExpenseId,
                    e.Amount,
                    e.Description,
                    e.ExpenseDate,
                    e.AttachmentPath,
                    e.Created,
                    e.Modified,
                    CategoryName = e.Category.CategoryName,
                    UserName = e.User.UserName
                })
                .ToListAsync();
            return Ok(expenses);
        }
        #endregion

        #region expenseByUser
        [HttpGet("ByUser/{userId}")]
        public async Task<IActionResult> GetExpensesByUser(int userId)
        {
            var expenses = await _context.Expenses
                .Where(e => e.UserId == userId)
                .Include(e => e.Category)
                .Include(e => e.User)
                .Select(e => new
                {
                    e.ExpenseId,
                    e.Amount,
                    e.Description,
                    e.ExpenseDate,
                    e.AttachmentPath,
                    e.Created,
                    e.Modified,
                    CategoryName = e.Category.CategoryName,
                    UserName = e.User.UserName
                })
                .ToListAsync();
            return Ok(expenses);
        }
        #endregion

        #region expenseSummary1MonthNyuser
        [HttpGet("Summary/LastMonth/ByUser/{userId}")]
        public async Task<IActionResult> GetExpenseSummaryLastMonthByUser(int userId)
        {
            var oneMonthAgo = DateTime.Now.AddMonths(-1);
            var summary = await _context.Expenses
                .Where(e => e.UserId == userId && e.ExpenseDate >= oneMonthAgo)
                .GroupBy(e => e.Category.CategoryName)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    TotalAmount = g.Sum(e => e.Amount)
                })
                .ToListAsync();
            return Ok(summary);
        }

        #endregion

        #region expenseReport
        [HttpGet("Report/ByUser/{userid}")]
        public async Task<IActionResult> GetExpenseReport(int userid)
        {
            var report = await _context.Expenses
                .Where(e => e.UserId == userid)
                .GroupBy(e => new { e.ExpenseDate.Year, e.ExpenseDate.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = g.Sum(e => e.Amount)
                })
                .ToListAsync();
            return Ok(report);
        }
        #endregion

        #region reportByCategoryForUser
        [HttpGet("ExpenseReport/ByCategory/{userId}")]
        public async Task<IActionResult> GetExpenseReportByCategoryForUser(int userId)
        {
            var report = await _context.Expenses
                .Where(e => e.UserId == userId)
                .GroupBy(e => e.Category.CategoryName)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    TotalAmount = g.Sum(e => e.Amount)
                })
                .ToListAsync();
            return Ok(report);
        }
        #endregion
    }
}
