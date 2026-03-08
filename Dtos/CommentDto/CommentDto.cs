namespace WebApplication1.Dtos.CommentDto;

public class CommentDto
{
    public int Id { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public string AuthorName { get; set; } = string.Empty;
    public int ArticleId { get; set; }
    public int AccountUserId { get; set; }
}