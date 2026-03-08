using System.ComponentModel.DataAnnotations.Schema;
using WebApplication1.Dtos.CommentDto;

namespace WebApplication1.Models;

[Table("Articles")]
public class Article
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public int AccountUserId { get; set; }
    public AccountUser AccountUser { get; set; }
    public List<Comment> Comments { get; set; } = new ();
}