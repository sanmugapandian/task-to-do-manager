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
[Route("api/dashboard")]
public sealed class DashboardController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> GetDashboard(CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var today = DateTime.UtcNow.Date;
        var tasks = db.Tasks.AsNoTracking().Where(task => task.UserId == userId);
        var total = await tasks.CountAsync(cancellationToken);
        var pending = await tasks.CountAsync(task => task.Status == TaskState.Pending, cancellationToken);
        var inProgress = await tasks.CountAsync(task => task.Status == TaskState.InProgress, cancellationToken);
        var completed = await tasks.CountAsync(task => task.Status == TaskState.Completed, cancellationToken);
        var overdue = await tasks.CountAsync(task => task.Status != TaskState.Completed && task.DueDate < today, cancellationToken);
        return Ok(new DashboardResponse
        {
            TotalTasks = total,
            PendingTasks = pending,
            InProgressTasks = inProgress,
            CompletedTasks = completed,
            OverdueTasks = overdue
        });
    }
}