using WebApplication1.Dtos.ArticleDto;
using WebApplication1.Models;

namespace WebApplication1.Mappers;

public static class ArticleMapper 
{
    public static ArticleDto ToArticleDto(this Article articleModel)
    {
        return new ArticleDto
        {
            Id = articleModel.Id,
            Title = articleModel.Title,
            Image = articleModel.Image,
            Description = articleModel.Description,
            CreatedAt = articleModel.CreatedAt,
            UpdatedAt = articleModel.UpdatedAt,
            AccountUserId = articleModel.AccountUserId,
            AuthorName = articleModel.AccountUser.UserName,
            Comments = articleModel.Comments.Select(c => c.ToCommentDto()).ToList()
        };
    }
        
    public static Article ToArticleFromCreateDto(this CreateArticleDto createArticleDto)
    {
        return new Article
        {
            Title = createArticleDto.Title,
            Image = createArticleDto.Image,
            Description = createArticleDto.Description,
        };
    }
    
    public static Article ToArticleFromUpdateDto(this UpdateArticleDto updateArticleDto)
    {
        return new Article
        {
            Title = updateArticleDto.Title,
            Image = updateArticleDto.Image,
            Description = updateArticleDto.Description,
            UpdatedAt = updateArticleDto.UpdatedAt,
        };
    }
}