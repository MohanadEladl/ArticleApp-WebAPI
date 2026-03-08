using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Extensions;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[Route("/api/user/profile")]
[ApiController]
[Authorize]

public class UserProfileController: ControllerBase
{
    private readonly UserManager<AccountUser> _userManager;
    private readonly IArticleRepository _articleRepo;
    private readonly IUserProfileRepository _userProfileRepo;

    public UserProfileController(UserManager<AccountUser> userManager,
        IArticleRepository ArticleRepo, IUserProfileRepository UserProfileRepo)
    {
        _userManager = userManager;
        _articleRepo = ArticleRepo;
        _userProfileRepo = UserProfileRepo;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var username = User.GetUserName();
        var accountUser = await _userManager.FindByNameAsync(username);
        var userProfile = await _userProfileRepo.GetUserProfileAsync(accountUser);
        return Ok(userProfile);
    }
    
    [HttpPost]
    public async Task<IActionResult> AddUserProfile(int id)
    {
        var username = User.GetUserName();
        var accountUser = await _userManager.FindByNameAsync(username);
        var article = await _articleRepo.GetArticleByIdAsync(id);

        if (article == null) return BadRequest("Article not found");

        var userProfile = await _userProfileRepo.GetUserProfileAsync(accountUser);
        
        if(userProfile.Any(a => a.Id == id)) return BadRequest("Article already added to profile");
        
        var userProfileModel = new UserProfile
        {
            AccountUserId = accountUser.Id,
            ArticleId = article.Id
        };
        
        await _userProfileRepo.CreateAsync(userProfileModel);

        if (userProfileModel == null)
        {
            return StatusCode(500,"Could not create");
        }
        else
        {
            return Created();
        }
    }
    
    [HttpDelete]
    public async Task<IActionResult> DeleteUserProfile(int id)
    {
        var username = User.GetUserName();
        var accountUser = await _userManager.FindByNameAsync(username);
        var userProfile = await _userProfileRepo.GetUserProfileAsync(accountUser);
        var filteredUserProfile = userProfile.Where(a => a.Id == id).ToList();

        if (filteredUserProfile.Count == 1)
        {
            await _userProfileRepo.DeleteUserProfileAsync(accountUser, id);
        }
        else
        {
            return BadRequest("Article not found in your profile");
        }
        
        return Ok();
    }
}