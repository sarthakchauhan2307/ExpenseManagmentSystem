using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpenseManagmentSystem.Models;

namespace ExpenseManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        #region configuration
        private readonly Models.ExpenseManagementSystemContext _context;
        public UserController(Models.ExpenseManagementSystemContext context)
        {
            _context = context;
        }
        #endregion

        #region get all users
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }
        #endregion

        #region addUser
        [HttpPost]
        public async Task<IActionResult> AddUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }
        #endregion

        #region get by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }
        #endregion

        #region delete 
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound();
                }
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return Ok();
            }
            #endregion

        #region update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, User User)
        {
            var existinguser = await _context.Users.FindAsync(id);
            if (existinguser == null)
            {
                return NotFound();
            }
            existinguser.UserName = User.UserName;
            existinguser.EmailAddress = User.EmailAddress;
            //existinguser.Password = User.Password;
            existinguser.MobileNo = User.MobileNo;
            existinguser.Modified = DateTime.Now;
            await _context.SaveChangesAsync();
            return Ok(existinguser);

        }
        #endregion

        #region changepassword
        [HttpPut("ChangePassword/{id}")]
        public async Task<IActionResult> ChangePassword(int id, string newPassword)
        {
            var existinguser = await _context.Users.FindAsync(id);
            if (existinguser == null)
            {
                return NotFound();
            }
            existinguser.Password = newPassword;
            existinguser.Modified = DateTime.Now;
            await _context.SaveChangesAsync();
            return Ok(existinguser);
        }
        #endregion
    }
}
