namespace WebApplication1.Dtos.CommentDto;

public class UpdateCommentDto
{
    public string Body { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}