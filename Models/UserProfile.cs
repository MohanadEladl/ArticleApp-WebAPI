using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("UserProfile")]
public class UserProfile
{ 
    public int ArticleId { get; set; }
    public int AccountUserId { get; set; }
    public AccountUser AccountUser { get; set; }
    public Article Article { get; set; }
}