using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Dtos.UserDto;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[Route("api/Account/user")]
[ApiController]
public class UserAccountController : ControllerBase
{
    private readonly UserManager<AccountUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly SignInManager<AccountUser> _signInManager;
    
    public UserAccountController(UserManager<AccountUser> userManager, ITokenService tokenService, SignInManager<AccountUser> signInManager)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _signInManager = signInManager;
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);
        var user = await _userManager
            .Users
            .FirstOrDefaultAsync(x => x.UserName == loginDto.Username.ToLower());
        
        if (user == null) return Unauthorized("Invalid Username!");

        if (await _userManager.IsLockedOutAsync(user))
        {
            var lockedOutEnd = await _userManager.GetLockoutEndDateAsync(user);
            var countdown = (int) (lockedOutEnd.Value.UtcDateTime - DateTime.UtcNow).TotalSeconds;
            return Unauthorized(new {messege = "Account Locked. Try again later!", Countdown = countdown });
            
        }
        
        var result = await _signInManager
            .CheckPasswordSignInAsync(user, loginDto.Password, true);

        if (!result.Succeeded)
        {
            if(result.IsLockedOut)
            {
                var lockoutEnd = await _userManager.GetLockoutEndDateAsync(user);
                var countdown = (int)(lockoutEnd.Value.UtcDateTime - DateTime.UtcNow).TotalSeconds;
                return Unauthorized(new { Message = "Account Locked Due to multiple failed login attempts. Try again later!", Countdown = countdown });
            }
            
            return Unauthorized("Username not found and/or password is incorrect!");
        }
            
            
        return Ok(
            new NewUserAccountDto
            {
                UserName = user.UserName,
                Email = user.Email,
                Token = await _tokenService.CreateToken(user),
                Countdown = 0
            }
        );
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        try {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
                
            var userAccount = new AccountUser
            {
                UserName = registerDto.Username,
                Email = registerDto.Email
            };
                
            var  createdUser = await _userManager.CreateAsync(userAccount, registerDto.Password);

            if (createdUser.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(userAccount, "User");
                if (roleResult.Succeeded)
                {
                    return Ok(
                        new NewUserAccountDto
                        {
                            UserName = userAccount.UserName,
                            Email = userAccount.Email,
                            Token = await _tokenService.CreateToken(userAccount)
                        });
                }
                else
                {
                    return StatusCode(500, roleResult.Errors);
                }
            }
            else
            {
                return StatusCode(500, createdUser.Errors);
            }
                   
        } 
        catch (Exception e) {
            return StatusCode(500, e);
        }
    }
    
    [HttpPost("forget-password")]
    public async Task<IActionResult> ForgetPassword(ForgetPasswordDto forgetPasswordDto)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);
        
        var user = await _userManager.FindByEmailAsync(forgetPasswordDto.Email);
        
        if (user == null)
            return Unauthorized("Invalid Email Address!");
        
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        
        return Ok(new { Token = token });
    }
    
    [HttpPut("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);
        
        var user = await _userManager.FindByEmailAsync(resetPasswordDto.Email);
        
        if (user == null)
            return Unauthorized("Invalid Email Address!");
        
        var result = await _userManager.ResetPasswordAsync(user, resetPasswordDto.Token, resetPasswordDto.NewPassword);
        
        if (result.Succeeded)
            return Ok("Password reset Successful!");
        
        return StatusCode(500, result.Errors);
    }
    
    [Authorize]
    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);
        
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return Unauthorized("Invalid User!");
        
        var result = await _userManager.ChangePasswordAsync(user, changePasswordDto.CurrentPassword, changePasswordDto.NewPassword);
        
        if (result.Succeeded)
            return Ok("Password change Successful!");
        
        return StatusCode(500, result.Errors);
    }
    
    [Authorize]
    [HttpDelete("DeleteAccount")]
    public async Task<IActionResult> DeleteAccount()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return Unauthorized("Invalid User!");
        
        var result = await _userManager.DeleteAsync(user);
        
        if (result.Succeeded)
            return Ok("Account Deleted Successfully!");
        
        return StatusCode(500, result.Errors);
    }
    
}