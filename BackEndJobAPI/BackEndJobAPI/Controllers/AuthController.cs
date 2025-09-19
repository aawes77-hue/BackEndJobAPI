using BackEndJobAPI.Data;
using BackEndJobAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BackEndJobAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JobContext _context;

        public AuthController(JobContext context)
        {
            _context = context;
        }

        // ✅ Register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            // Normalize input
            user.UserId = user.UserId.Trim();
            user.Password = user.Password.Trim();
            user.Role = user.Role.ToLower().Trim();

            if (await _context.Users.AnyAsync(u => u.UserId.ToLower() == user.UserId.ToLower()))
            {
                return BadRequest("UserId already exists!");
            }

            // Force Id = 0, taaki EF naya row insert kare aur Postgres auto-increment use kare
            user.Id = 0;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User registered successfully!", user.UserId, user.Role });
        }

        // ✅ Login (Case-insensitive + Trim + Debug logs)
        [HttpPost("login")]
        public IActionResult Login([FromBody] User login)
        {
            var user = _context.Users
                .FirstOrDefault(u =>
                    u.UserId.ToLower().Trim() == login.UserId.ToLower().Trim() &&
                    u.Password.Trim() == login.Password.Trim());

            if (user == null)
            {
                return Unauthorized("Invalid credentials.");
            }

            return Ok(new { message = "Login successful", user.UserId, user.Role });
        }

        // ✅ DELETE User by Id
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User deleted successfully!" });
        }
    }
}
