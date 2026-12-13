using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Models;

public sealed class Category
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    [MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    public User User { get; set; } = null!;
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}