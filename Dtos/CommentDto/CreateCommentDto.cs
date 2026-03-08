namespace WebApplication1.Dtos.CommentDto;

public class CreateCommentDto
{
    public string Body { get; set; } = string.Empty;
    public int ArticleId { get; set; }
}