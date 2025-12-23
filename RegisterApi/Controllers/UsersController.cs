using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using RegisterApi.Models;

namespace RegisterApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;

        public UsersController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _userManager.Users
                .Select(u => new
                {
                    id = u.Id,
                    fullName = string.IsNullOrWhiteSpace(u.FullName) ? u.UserName : u.FullName,
                    email = u.Email,
                    role = "User",
                    status = u.IsActive ? "Active" : "Inactive",
                    createdAt = u.CreatedAt ?? DateTime.Now
                })
                .ToList();

            return Ok(users);
        }

      
        [HttpPut("{id}/email")]
        public async Task<IActionResult> UpdateEmail(string id, [FromBody] string email)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.Email = email;
            user.UserName = email;

            await _userManager.UpdateAsync(user);
            return Ok();
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            await _userManager.DeleteAsync(user);
            return Ok();
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            user.IsActive = false;
            await _userManager.UpdateAsync(user);

            return Ok();
        }
    }
}
