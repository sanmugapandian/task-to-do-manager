using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Models;

public enum TaskPriority
{
    Low,
    Medium,
    High
}

public enum TaskState
{
    Pending,
    InProgress,
    Completed
}

public sealed class TaskItem
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    [MaxLength(180)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    public Guid? CategoryId { get; set; }
    public TaskPriority Priority { get; set; }
    public TaskState Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public User User { get; set; } = null!;
    public Category? Category { get; set; }
}