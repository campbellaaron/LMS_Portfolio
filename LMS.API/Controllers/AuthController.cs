using LMS.Domain.Entities;
using LMS.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;

        public AuthController(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<UserInfo>> GetCurrentUser()
        {
            // 1. Get the ID from the Token
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            // 2. Get the Real User from DB
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            // 3. Translate the Role Integer to a String
            string roleName = user.Role switch
            {
                0 => "Student",
                1 => "Instructor",
                2 => "Admin",
                _ => "Guest"
            };

            // 4. Return the Info
            return Ok(new UserInfo
            {
                Id = user.Id,
                Email = user.Email!,
                Role = roleName
            });
        }
    }
}