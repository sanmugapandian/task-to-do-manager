using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TaskManager.Api.Data;
using TaskManager.Api.Models;

#nullable disable

namespace TaskManager.Api.Migrations;

[DbContext(typeof(AppDbContext))]
public sealed class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11")
            .HasAnnotation("Relational:MaxIdentifierLength", 64);

        modelBuilder.Entity("TaskManager.Api.Models.User", entity =>
        {
            entity.Property<Guid>("Id").HasColumnType("char(36)");
            entity.Property<string>("Name").HasMaxLength(120).HasColumnType("varchar(120)");
            entity.Property<string>("Email").HasMaxLength(254).HasColumnType("varchar(254)");
            entity.Property<string>("PasswordHash").HasMaxLength(512).HasColumnType("varchar(512)");
            entity.Property<DateTime>("CreatedAt").HasColumnType("datetime(6)");
            entity.Property<string>("PasswordResetTokenHash").HasMaxLength(64).HasColumnType("varchar(64)");
            entity.Property<DateTime?>("PasswordResetExpiresAt").HasColumnType("datetime(6)");
            entity.HasKey("Id");
            entity.HasIndex("Email").IsUnique();
            entity.ToTable("Users");
        });

        modelBuilder.Entity("TaskManager.Api.Models.Category", entity =>
        {
            entity.Property<Guid>("Id").HasColumnType("char(36)");
            entity.Property<Guid>("UserId").HasColumnType("char(36)");
            entity.Property<string>("Name").IsRequired().HasMaxLength(60).HasColumnType("varchar(60)");
            entity.HasKey("Id");
            entity.HasIndex("UserId", "Name").IsUnique();
            entity.ToTable("Categories");
        });

        modelBuilder.Entity("TaskManager.Api.Models.TaskItem", entity =>
        {
            entity.Property<Guid>("Id").HasColumnType("char(36)");
            entity.Property<Guid>("UserId").HasColumnType("char(36)");
            entity.Property<string>("Title").IsRequired().HasMaxLength(180).HasColumnType("varchar(180)");
            entity.Property<string>("Description").IsRequired().HasMaxLength(4000).HasColumnType("varchar(4000)");
            entity.Property<Guid?>("CategoryId").HasColumnType("char(36)");
            entity.Property<TaskPriority>("Priority").HasConversion<string>().HasMaxLength(16).HasColumnType("varchar(16)");
            entity.Property<TaskState>("Status").HasConversion<string>().HasMaxLength(16).HasColumnType("varchar(16)");
            entity.Property<DateTime?>("DueDate").HasColumnType("datetime(6)");
            entity.Property<DateTime>("CreatedAt").HasColumnType("datetime(6)");
            entity.Property<DateTime>("UpdatedAt").HasColumnType("datetime(6)");
            entity.HasKey("Id");
            entity.HasIndex("CategoryId");
            entity.HasIndex("UserId", "Status", "DueDate");
            entity.ToTable("Tasks");
        });

        modelBuilder.Entity("TaskManager.Api.Models.Category", entity =>
        {
            entity.HasOne("TaskManager.Api.Models.User", "User")
                .WithMany("Categories").HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            entity.Navigation("User");
        });

        modelBuilder.Entity("TaskManager.Api.Models.TaskItem", entity =>
        {
            entity.HasOne("TaskManager.Api.Models.Category", "Category")
                .WithMany("Tasks").HasForeignKey("CategoryId").OnDelete(DeleteBehavior.SetNull);
            entity.HasOne("TaskManager.Api.Models.User", "User")
                .WithMany("Tasks").HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            entity.Navigation("Category");
            entity.Navigation("User");
        });

        modelBuilder.Entity("TaskManager.Api.Models.User", entity =>
        {
            entity.Navigation("Categories");
            entity.Navigation("Tasks");
        });

        modelBuilder.Entity("TaskManager.Api.Models.Category", entity => entity.Navigation("Tasks"));
    }
}