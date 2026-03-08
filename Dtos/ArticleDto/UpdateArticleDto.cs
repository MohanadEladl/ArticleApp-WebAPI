namespace WebApplication1.Dtos.ArticleDto;

public class UpdateArticleDto
{
    public string Title { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}