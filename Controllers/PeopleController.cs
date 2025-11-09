using ExpenseManagmentSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        #region configuration
        private readonly Models.ExpenseManagementSystemContext _context;
        public PeopleController(Models.ExpenseManagementSystemContext context)
        {
            _context = context;
        }
        #endregion

        #region getall
        [HttpGet]
        public async Task<IActionResult> GetAllPeople()
        {
            var people = await _context.Users.ToListAsync();
            return Ok(people);
        }
        #endregion

        #region addperson
        [HttpPost]
        public async Task<IActionResult> AddPerson(Person person)
        {
            _context.People.Add(person);
            await _context.SaveChangesAsync();
            return Ok(person);
        }
        #endregion
    }
}
