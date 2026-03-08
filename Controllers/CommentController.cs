using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos.CommentDto;
using WebApplication1.Interfaces;
using WebApplication1.Mappers;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[Route("api/comment")]
[ApiController]
[Authorize]
public class CommentController : ControllerBase
{
    private readonly ICommentRepository _commentRepo;

    public CommentController(ICommentRepository commentRepo)
    {
        _commentRepo = commentRepo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var comments = await _commentRepo.GetAllAsync();
        
        var commentDto = comments.Select(c => c.ToCommentDto());
        
        return Ok(commentDto);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var comment = await _commentRepo.GetByIdAsync(id);

        if (comment == null)
        {
            return NotFound();
        }
        
        return Ok(comment.ToCommentDto());
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCommentDto commentDto)
    {
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Sid)?.Value;
        
        var comment = commentDto.ToCommentFromCreateDto();
        comment.AccountUserId = int.Parse(userIdClaim);

        await _commentRepo.AddAsync(comment, comment.AccountUserId);
        
        comment = await _commentRepo.GetByIdAsync(comment.Id);
        
        return CreatedAtAction(nameof(GetById),new { id = comment.Id }, comment.ToCommentDto());
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCommentDto commentDto)
    {
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Sid)?.Value;
        
        var comment = commentDto.ToCommentFromUpdateDto();
        comment.AccountUserId = int.Parse(userIdClaim);
        
        var updatedComment = await _commentRepo.UpdateAsync(id, comment);
        
        updatedComment = await _commentRepo.GetByIdAsync(updatedComment.Id);
        
        return Ok(updatedComment.ToCommentDto());
    }
    
    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Sid)?.Value;
        
        var comment = await _commentRepo.DeleteAsync(id, int.Parse(userIdClaim));
        
        if (comment == null)
        {
            return NotFound();
        }
        
        comment = await _commentRepo.GetByIdAsync(comment.Id);
        
        return Ok(comment.ToCommentDto());
    }
}
