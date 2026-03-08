using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Models;

public class AccountUser : IdentityUser<int>
{
    public DateTime LastLogin { get; set; } = DateTime.Now;
    public List<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();
    public List<Comment> Comments { get; set; } = new List<Comment>();
    public List<Article> Articles { get; set; } = new List<Article>();
}