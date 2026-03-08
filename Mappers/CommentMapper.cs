using WebApplication1.Dtos.CommentDto;
using WebApplication1.Models;

namespace WebApplication1.Mappers;

public static class CommentMapper
{
    public static CommentDto ToCommentDto(this Comment commentModel)
    {
        return new CommentDto
        {
            Id = commentModel.Id,
            Body = commentModel.Body,
            CreatedAt = commentModel.CreatedAt,
            UpdatedAt = commentModel.UpdatedAt,
            AuthorName = commentModel.AccountUser.UserName,
            ArticleId = commentModel.ArticleId,
            AccountUserId = commentModel.AccountUserId
        };
    }
    
    public static Comment ToCommentFromCreateDto(this CreateCommentDto createCommentDto)
    {
        return new Comment
        {
            Body = createCommentDto.Body,
            ArticleId = createCommentDto.ArticleId,
        };
    }
    
    public static Comment ToCommentFromUpdateDto(this UpdateCommentDto updateCommentDto)
    {
        return new Comment
        {
            Body = updateCommentDto.Body,
            UpdatedAt = DateTime.Now
        };
    }
}