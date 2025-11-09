using ExpenseManagmentSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncomeController : ControllerBase
    {
        #region configuration
        private readonly Models.ExpenseManagementSystemContext _context;
        public IncomeController(Models.ExpenseManagementSystemContext context)
        {
            _context = context;
        }
        #endregion

        #region getall
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var income = await _context.Incomes
                                .Include(i => i.User)
                                .Include(i => i.Category)
                                .Select(i => new
                                {
                                    i.IncomeId,
                                    i.IncomeDate,
                                    i.Amount,
                                    i.Description,
                                    i.Created,
                                    i.Modified,
                                    UserName = i.User.UserName,
                                    CategoryName = i.Category.CategoryName
                                })
                                .ToListAsync();
            return Ok(income);
        }
        #endregion

        #region addincome
        [HttpPost]
        public async Task<IActionResult> AddIncome(Income income)
        {
            _context.Incomes.Add(income);
            await _context.SaveChangesAsync();
            return Ok(income);
        }
        #endregion

        #region update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Income income)
        {
            var existingIncome = await _context.Incomes.FindAsync(id);
            if (existingIncome == null)
            {
                return NotFound();
            }
            existingIncome.Amount = income.Amount;
            existingIncome.Modified = income.Modified;
            existingIncome.CategoryId = income.CategoryId;
            existingIncome.Description = income.Description;
            await _context.SaveChangesAsync();
            return Ok(existingIncome);
        }
        #endregion

        #region delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var income = await _context.Incomes.FindAsync(id);
            if (income == null)
            {
                return NotFound();
            }
            _context.Incomes.Remove(income);
            await _context.SaveChangesAsync();
            return Ok();
        }
        #endregion

        #region getIncomeByuser
        [HttpGet("Byuser/{userId}")]
        public async Task<IActionResult> GetIncomeByUser(int userId)
        {
            var incomes = await _context.Incomes
                                .Where(i => i.UserId == userId)
                                .Include(i => i.Category)
                                .Select(i => new
                                {
                                    i.IncomeId,
                                    i.IncomeDate,
                                    i.Amount,
                                    i.Description,
                                    i.Created,
                                    i.Modified,
                                    CategoryName = i.Category.CategoryName
                                })
                                .ToListAsync();
            return Ok(incomes);
        }
        #endregion

        #region getIncomeBycategory
        [HttpGet("ByCategory/{categoryId}")]
        public async Task<IActionResult> GetIncomeByCategory(int categoryId)
        {
            var incomes = await _context.Incomes
                                .Where(i => i.CategoryId == categoryId)
                                .Include(i => i.User)
                                .Select(i => new
                                {
                                    i.IncomeId,
                                    i.IncomeDate,
                                    i.Amount,
                                    i.Description,
                                    i.Created,
                                    i.Modified,
                                    UserName = i.User.UserName
                                })
                                .ToListAsync();
            return Ok(incomes);
        }
        #endregion

        #region getMonthlyIncomeReport
        [HttpGet("summary/{userId}")]
        public async Task<IActionResult> GetMonthlyIncomeReport(int userId)
        {
            var monthlyIncome = await _context.Incomes
                .Where(i => i.UserId == userId)
                .GroupBy(i => new { i.IncomeDate.Year, i.IncomeDate.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalIncome = g.Sum(i => i.Amount)
                })
                .OrderBy(r => r.Year).ThenBy(r => r.Month)
                .ToListAsync();
            return Ok(monthlyIncome);
        }
        #endregion

        #region reportBycategoryForuser
        [HttpGet("IncomReport/ByCategory/{userId}")]
        public async Task<IActionResult> GetIncomeReportByCategoryForUser(int userId)
        {
            var report = await _context.Incomes
                .Where(i => i.UserId == userId)
                .GroupBy(e => e.Category.CategoryName)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    TotalAmount = g.Sum(i => i.Amount)
                })
                .ToListAsync();
            return Ok(report);
                                
        }
        #endregion
    }
}
