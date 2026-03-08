using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Repository;

public class CommentRepository : ICommentRepository
{
    private readonly ApplicationDbContext _context;
    public CommentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Comment>> GetAllAsync()
    {
        return await _context.Comments
            .Include(c => c.AccountUser)
            .ToListAsync();
    }

    public async Task<Comment?> GetByIdAsync(int id)
    {
        return await _context.Comments
            .Include(c => c.AccountUser)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Comment> AddAsync(Comment comment, int userId)
    {
        comment.AccountUserId = userId;
        await _context.Comments.AddAsync(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public async Task<Comment?> UpdateAsync(int id, Comment comment)
    {
        var existingComment = await _context.Comments.FirstOrDefaultAsync(x => x.Id == id);

        if (existingComment == null || existingComment.AccountUserId != comment.AccountUserId)
        {
            throw new Exception("Comment not found and/or you are not the owner of this comment.");
        }

        existingComment.Body = comment.Body;

        await _context.SaveChangesAsync();

        return existingComment;
    }

    public async Task<Comment?> DeleteAsync(int id, int userId)
    {
        var existingComment = await _context.Comments.FirstOrDefaultAsync(x => x.Id == id);

        if (existingComment == null || existingComment.AccountUserId != userId)
        {
            throw new Exception("Comment not found and/or you are not the owner of this comment.");
        }

        _context.Comments.Remove(existingComment);
        await _context.SaveChangesAsync();

        return existingComment;
    }
}