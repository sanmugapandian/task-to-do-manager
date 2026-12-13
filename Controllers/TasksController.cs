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
[Route("api/tasks")]
public sealed class TasksController(AppDbContext db) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaskResponse>>> GetTasks(
        [FromQuery] string? search,
        [FromQuery] TaskState? status,
        [FromQuery] TaskPriority? priority,
        [FromQuery] Guid? categoryId,
        [FromQuery] bool? overdue,
        [FromQuery] string? sort,
        CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        IQueryable<TaskItem> query = db.Tasks.AsNoTracking().Include(task => task.Category)
            .Where(task => task.UserId == UserId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(task => task.Title.Contains(term));
        }
        if (status.HasValue) query = query.Where(task => task.Status == status.Value);
        if (priority.HasValue) query = query.Where(task => task.Priority == priority.Value);
        if (categoryId.HasValue) query = query.Where(task => task.CategoryId == categoryId.Value);
        if (overdue == true) query = query.Where(task => task.Status != TaskState.Completed && task.DueDate < today);

        query = string.Equals(sort, "created", StringComparison.OrdinalIgnoreCase)
            ? query.OrderByDescending(task => task.CreatedAt)
            : query.OrderBy(task => task.DueDate == null).ThenBy(task => task.DueDate).ThenByDescending(task => task.Priority);

        var tasks = await query.ToListAsync(cancellationToken);
        return Ok(tasks.Select(ToResponse).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaskResponse>> GetTask(Guid id, CancellationToken cancellationToken)
    {
        var task = await db.Tasks.AsNoTracking().Include(item => item.Category)
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == UserId, cancellationToken);
        return task is null ? NotFound() : Ok(ToResponse(task));
    }

    [HttpPost]
    public async Task<ActionResult<TaskResponse>> CreateTask(TaskWriteRequest request, CancellationToken cancellationToken)
    {
        if (!await OwnsCategory(request.CategoryId, cancellationToken))
        {
            return BadRequest(new { message = "Select a category that belongs to your account." });
        }

        var now = DateTime.UtcNow;
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            UserId = UserId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            CategoryId = request.CategoryId,
            Priority = request.Priority,
            Status = request.Status,
            DueDate = NormalizeDate(request.DueDate),
            CreatedAt = now,
            UpdatedAt = now
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync(cancellationToken);
        await db.Entry(task).Reference(item => item.Category).LoadAsync(cancellationToken);
        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, ToResponse(task));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TaskResponse>> UpdateTask(Guid id, TaskWriteRequest request, CancellationToken cancellationToken)
    {
        var task = await db.Tasks.Include(item => item.Category)
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == UserId, cancellationToken);
        if (task is null) return NotFound();
        if (!await OwnsCategory(request.CategoryId, cancellationToken))
        {
            return BadRequest(new { message = "Select a category that belongs to your account." });
        }

        task.Title = request.Title.Trim();
        task.Description = request.Description.Trim();
        task.CategoryId = request.CategoryId;
        task.Priority = request.Priority;
        task.Status = request.Status;
        task.DueDate = NormalizeDate(request.DueDate);
        task.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        await db.Entry(task).Reference(item => item.Category).LoadAsync(cancellationToken);
        return Ok(ToResponse(task));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTask(Guid id, CancellationToken cancellationToken)
    {
        var task = await db.Tasks.SingleOrDefaultAsync(item => item.Id == id && item.UserId == UserId, cancellationToken);
        if (task is null) return NotFound();
        db.Tasks.Remove(task);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private Task<bool> OwnsCategory(Guid? categoryId, CancellationToken cancellationToken) =>
        categoryId is null
            ? Task.FromResult(true)
            : db.Categories.AnyAsync(category => category.Id == categoryId && category.UserId == UserId, cancellationToken);

    private static DateTime? NormalizeDate(DateTime? date) => date?.Date;

    private static TaskResponse ToResponse(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        CategoryId = task.CategoryId,
        CategoryName = task.Category?.Name,
        Priority = task.Priority,
        Status = task.Status,
        DueDate = task.DueDate,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt
    };
}