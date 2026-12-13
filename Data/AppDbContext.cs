using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Models;

namespace TaskManager.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.Email).HasMaxLength(254).IsRequired();
            entity.Property(user => user.Name).HasMaxLength(120).IsRequired();
            entity.Property(user => user.PasswordHash).HasMaxLength(512).IsRequired();
            entity.Property(user => user.PasswordResetTokenHash).HasMaxLength(64);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(category => category.Id);
            entity.HasIndex(category => new { category.UserId, category.Name }).IsUnique();
            entity.Property(category => category.Name).HasMaxLength(60).IsRequired();
            entity.HasOne(category => category.User).WithMany(user => user.Categories)
                .HasForeignKey(category => category.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(task => task.Id);
            entity.HasIndex(task => new { task.UserId, task.Status, task.DueDate });
            entity.Property(task => task.Title).HasMaxLength(180).IsRequired();
            entity.Property(task => task.Description).HasMaxLength(4000).IsRequired();
            entity.Property(task => task.Priority).HasConversion<string>().HasMaxLength(16);
            entity.Property(task => task.Status).HasConversion<string>().HasMaxLength(16);
            entity.HasOne(task => task.User).WithMany(user => user.Tasks)
                .HasForeignKey(task => task.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(task => task.Category).WithMany(category => category.Tasks)
                .HasForeignKey(task => task.CategoryId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}