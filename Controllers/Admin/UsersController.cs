using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Dtos.AdminDto;
using WebApplication1.Models;

namespace WebApplication1.Controllers.Admin;

[Route("api/admin/users")]
[ApiController]
[Authorize(Roles = "Admin")]

public class UsersController : ControllerBase
{
    private readonly UserManager<AccountUser> _userManager;
    
    public UsersController( UserManager<AccountUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userManager.Users
            .Select(user => new DisplayDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                LastLogin = user.LastLogin
            })
            .ToListAsync();

    return Ok(users);
    }
    
    [HttpPut("UnlockUser/{id}")]
    public async Task<IActionResult> UnlockUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        user.LockoutEnd = DateTimeOffset.UtcNow;
        await _userManager.UpdateAsync(user);
        return Ok("User Unlocked!");
    }
}