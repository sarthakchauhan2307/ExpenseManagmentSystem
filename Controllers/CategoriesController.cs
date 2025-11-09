using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CategoriesController : ControllerBase
    {
        #region configuration
        private readonly Models.ExpenseManagementSystemContext _context;
        public CategoriesController(Models.ExpenseManagementSystemContext context)
        {
            _context = context;
        }
        #endregion

        #region getall
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _context.Categories.ToListAsync();
            return Ok(categories);
        }
        #endregion

        #region addcategarory
        [HttpPost]
        public async Task<IActionResult> AddCategory(Models.Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return Ok(category);
        }
        #endregion

        #region getbyid
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
        #endregion

        #region update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Models.Category category)
        {
            var existingCategory = await _context.Categories.FindAsync(id);
            if (existingCategory == null)
            {
                return NotFound();
            }
            existingCategory.CategoryName = category.CategoryName;
            existingCategory.IsExpense = category.IsExpense;
            existingCategory.IsIncome = category.IsIncome;
            existingCategory.IsActive = category.IsActive;
            await _context.SaveChangesAsync();
            return Ok(existingCategory);
        }
        #endregion

        #region delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return Ok();
        }
        #endregion

        #region categoriesByIncome
        [HttpGet("Income/{userId}")]
        public async Task<IActionResult> GetCategoriesByIncome(int userId)
        {
            var categories = await _context.Categories
                .Where(c => c.UserId == userId && c.IsIncome)
                .ToListAsync();
            return Ok(categories);
        }
        #endregion

        #region categoriesByExpense
        [HttpGet("Expense/{userId}")]
        public async Task<IActionResult> GetCategoriesByExpense(int userId)
        {
            var categories = await _context.Categories
                .Where(c => c.UserId == userId && c.IsExpense)
                .ToListAsync();
            return Ok(categories);
        }
        #endregion
    }
}
