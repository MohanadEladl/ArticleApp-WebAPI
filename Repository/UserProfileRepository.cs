using WebApplication1.Data;
using WebApplication1.Interfaces;
using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Repository;

public class UserProfileRepository : IUserProfileRepository
{
    private readonly ApplicationDbContext _context;
    public UserProfileRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Article>> GetUserProfileAsync(AccountUser user)
    {
        return await _context.UserProfiles.Where(u => u.AccountUserId == user.Id)
            .Select(article => new Article
            {
                Id = article.Article.Id,
                Title = article.Article.Title,
                Image = article.Article.Image,
                Description = article.Article.Description,
                CreatedAt = article.Article.CreatedAt,
                UpdatedAt = article.Article.UpdatedAt,
            }).ToListAsync();
    }

    public async Task<UserProfile> CreateAsync(UserProfile user)
    {
        await _context.UserProfiles.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<UserProfile> DeleteUserProfileAsync(AccountUser user, int id)
    {
        var userProfileModel = await _context.UserProfiles.FirstOrDefaultAsync(u => u.AccountUserId == user.Id && u.ArticleId == id);

        if (userProfileModel == null)
        {
            return null;
        }
        
        _context.UserProfiles.Remove(userProfileModel);
        await _context.SaveChangesAsync();
        return userProfileModel;
    }
}