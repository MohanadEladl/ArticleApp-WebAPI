using WebApplication1.Models;

namespace WebApplication1.Interfaces;

public interface IArticleRepository
{
        Task<List<Article>> GetAllAsync();
        Task<Article?> GetByIdAsync(int id);
        Task<Article?> GetArticleByIdAsync(int id);
        Task<Article> AddAsync(Article article, int userId);
        Task<Article?> UpdateAsync(int id, Article article);
        Task<Article?> DeleteAsync(int id, int userId);
}