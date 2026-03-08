namespace WebApplication1.Dtos.ArticleDto;

public class ArticleDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public string AuthorName { get; set; } = string.Empty;
    public List<CommentDto.CommentDto> Comments { get; set; } = new ();
    
    
    public int AccountUserId { get; set; }
}