using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("Comments")]
public class Comment
{
    public int Id { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public int ArticleId { get; set; }
    public Article Article { get; set; }
    public int AccountUserId { get; set; }
    public AccountUser AccountUser { get; set; }
}