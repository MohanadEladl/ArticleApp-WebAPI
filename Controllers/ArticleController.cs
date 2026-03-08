using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos.ArticleDto;
using WebApplication1.Interfaces;
using WebApplication1.Mappers;

namespace WebApplication1.Controllers;

[Route("api/article")]
[ApiController]
[Authorize]
public class ArticleController : ControllerBase
{
    private readonly IArticleRepository _articleRepo;
    
    public ArticleController(IArticleRepository articleRepo)
    {
        _articleRepo = articleRepo;
    }
    
    [HttpGet]
    [Produces(typeof(ArticleDto))]
    public async Task<IActionResult> GetAll()
    {
        var articles = await _articleRepo.GetAllAsync();
        
        var articleDto = articles.Select(a => a.ToArticleDto());

        return Ok(articleDto);
    }

    [HttpGet("{id}")]
    [Produces(typeof(ArticleDto))]
    public async Task<IActionResult> GetById(int id)
    {
        var article = await _articleRepo.GetByIdAsync(id);

        if (article == null)
        {
            return NotFound();
        }
        
        return Ok(article.ToArticleDto());
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateArticleDto articleDto)
    {
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Sid)?.Value;
        
        var article = articleDto.ToArticleFromCreateDto();
        article.AccountUserId = int.Parse(userIdClaim);

        await _articleRepo.AddAsync(article, article.AccountUserId);

        article = await _articleRepo.GetByIdAsync(article.Id);
        
        return CreatedAtAction(nameof(GetById),new { id = article.Id }, article.ToArticleDto());
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateArticleDto articleDto)
    {
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Sid)?.Value;
        
        var article = articleDto.ToArticleFromUpdateDto();
        article.AccountUserId = int.Parse(userIdClaim);

        var updatedArticle = await _articleRepo.UpdateAsync(id, article);
        
        updatedArticle = await _articleRepo.GetByIdAsync(updatedArticle.Id);

        return Ok(updatedArticle.ToArticleDto());
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Sid)?.Value;
        
        var article = await _articleRepo.DeleteAsync(id, int.Parse(userIdClaim));

        if (article == null)
        {
            return NotFound();
        }
        
        article = await _articleRepo.GetByIdAsync(article.Id);

        return Ok(article.ToArticleDto());
    }
}