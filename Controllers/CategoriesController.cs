using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;

namespace TaskManager.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/categories")]
public sealed class CategoriesController(AppDbContext db) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetCategories(CancellationToken cancellationToken)
    {
        var categories = await db.Categories.AsNoTracking().Where(category => category.UserId == UserId)
            .OrderBy(category => category.Name)
            .Select(category => new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                TaskCount = category.Tasks.Count
            }).ToListAsync(cancellationToken);
        return Ok(categories);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> CreateCategory(CategoryWriteRequest request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        if (await db.Categories.AnyAsync(category => category.UserId == UserId && category.Name == name, cancellationToken))
        {
            return Conflict(new { message = "A category with this name already exists." });
        }

        var category = new Category { Id = Guid.NewGuid(), UserId = UserId, Name = name };
        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetCategories), null,
            new CategoryResponse { Id = category.Id, Name = category.Name });
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CategoryResponse>> UpdateCategory(Guid id, CategoryWriteRequest request, CancellationToken cancellationToken)
    {
        var category = await db.Categories.SingleOrDefaultAsync(item => item.Id == id && item.UserId == UserId, cancellationToken);
        if (category is null) return NotFound();
        var name = request.Name.Trim();
        if (await db.Categories.AnyAsync(item => item.UserId == UserId && item.Id != id && item.Name == name, cancellationToken))
        {
            return Conflict(new { message = "A category with this name already exists." });
        }

        category.Name = name;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new CategoryResponse { Id = category.Id, Name = category.Name, TaskCount = await db.Tasks.CountAsync(task => task.CategoryId == id, cancellationToken) });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken cancellationToken)
    {
        var category = await db.Categories.SingleOrDefaultAsync(item => item.Id == id && item.UserId == UserId, cancellationToken);
        if (category is null) return NotFound();
        db.Categories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}