using WebApplication1.Models;

namespace WebApplication1.Interfaces;

public interface IUserProfileRepository
{
    Task<List<Article>> GetUserProfileAsync(AccountUser user);
    Task<UserProfile> CreateAsync(UserProfile user);
    Task<UserProfile> DeleteUserProfileAsync(AccountUser user, int id);
}