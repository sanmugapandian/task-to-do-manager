using System.ComponentModel.DataAnnotations;
using TaskManager.Api.Models;

namespace TaskManager.Api.DTOs;

public sealed class TaskWriteRequest
{
    [Required, StringLength(180, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    [StringLength(4000)]
    public string Description { get; init; } = string.Empty;

    public Guid? CategoryId { get; init; }
    public TaskPriority Priority { get; init; } = TaskPriority.Medium;
    public TaskState Status { get; init; } = TaskState.Pending;
    public DateTime? DueDate { get; init; }
}

public sealed class TaskResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Guid? CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public TaskPriority Priority { get; init; }
    public TaskState Status { get; init; }
    public DateTime? DueDate { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public sealed class DashboardResponse
{
    public int TotalTasks { get; init; }
    public int PendingTasks { get; init; }
    public int InProgressTasks { get; init; }
    public int CompletedTasks { get; init; }
    public int OverdueTasks { get; init; }
}