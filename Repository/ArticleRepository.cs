using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Repository;

public class ArticleRepository : IArticleRepository
{
    private readonly ApplicationDbContext _context;
    
    public ArticleRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<Article>> GetAllAsync()
    {
        return await _context.Articles
            .Include(a => a.AccountUser)
            .Include(a => a.Comments)
                .ThenInclude(c => c.AccountUser)
            .ToListAsync();
    }
    
    public async Task<Article?> GetByIdAsync(int id)
    {
        return await _context.Articles
            .Include(a => a.AccountUser)
            .Include(a => a.Comments)
                .ThenInclude(c => c.AccountUser)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Article?> GetArticleByIdAsync(int id)
    {
        return await _context.Articles.FirstOrDefaultAsync(a => a.Id == id);
    }
    
    public async Task<Article> AddAsync(Article article, int userId)
    {
        article.AccountUserId = userId;
        await _context.Articles.AddAsync(article);
        await _context.SaveChangesAsync();
        return article;
    }
    
    public async Task<Article?> UpdateAsync(int id, Article article)
    {
        var existingArticle = await _context.Articles.FirstOrDefaultAsync(x => x.Id == id);

        if (existingArticle == null || existingArticle.AccountUserId != article.AccountUserId)
        {
            throw new Exception("Article not found and/or you are not the owner of this article.");
        }

        existingArticle.Title = article.Title;
        existingArticle.Image = article.Image;
        existingArticle.Description = article.Description;
        

        await _context.SaveChangesAsync();

        return existingArticle;
    }
    
    public async Task<Article?> DeleteAsync(int id,int userId)
    {
        var existingArticle = await _context.Articles.FirstOrDefaultAsync(x => x.Id == id);

        if (existingArticle == null || existingArticle.AccountUserId != userId)
        {
            throw new Exception("Article not found and/or you are not the owner of this article.");
        }

        _context.Articles.Remove(existingArticle);
        await _context.SaveChangesAsync();

        return existingArticle;
    }
}