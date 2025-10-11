using Microsoft.EntityFrameworkCore;
using DevConnect.Domain.Entities;
using System.Reflection.Metadata;

namespace DevConnect.Infrastructure.Data;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<TechStack> TechStack { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<ActivityLog> ActivityLog { get; set; }
    public DbSet<Board> Boards { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<TaskList> TaskLists { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskList>(list =>
        {
            list.HasKey(l => l.Id);
            list.Property(l => l.Title);
            list.Property(l => l.Description);
            list.HasMany(l => l.Tasks).WithOne(t => t.TaskList);
            list.HasOne(l => l.Board)
                .WithMany(l => l.TaskList)
                .HasForeignKey(l => l.BoardId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TaskItem>(item =>
        {
            item.HasKey(i => i.Id);
            item.Property(i => i.Title);
            item.Property(i => i.Description);
            item.Property(i => i.Deadline);
            item.Property(i => i.CreatedAt);
            item.Property(i => i.UpdatedAt);
            item.HasOne(i => i.Creator)
                .WithMany()
                .HasForeignKey(i => i.CreatorId)
                .OnDelete(DeleteBehavior.Cascade);
            item.HasMany(i => i.Assignees).WithMany();
            item.HasMany(i => i.Comments)
                .WithOne(i=>i.Task)
                .HasForeignKey(i=>i.TaskId);
        });

        modelBuilder.Entity<Notification>(not =>
        {
            not.HasKey(n => n.Id);
            not.Property(n => n.Title);
            not.Property(n => n.CreatedAt);
            not.Property(n => n.Description);
            not.Property(n => n.Type).HasConversion<string>();
        });

        modelBuilder.Entity<Board>(board =>
        {
            board.HasKey(b => b.Id);
            board.Property(b => b.Title);
            board.HasMany(b => b.TaskList)
                .WithOne(b => b.Board)
                .HasForeignKey(b => b.BoardId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ActivityLog>(activity =>
        {
            activity.HasKey(a => a.Id);
            activity.Property(a => a.Type)
                    .HasConversion<string>().IsRequired();
            activity.Property(a => a.Metadata)
                    .HasColumnType("nvarchar(max)");
            activity.Property(a => a.Target);
            activity.Property(a => a.TargetRecordId);
            activity.HasOne(a => a.Executor)
                    .WithMany()
                    .HasForeignKey(a => a.ExecutorId)
                    .OnDelete(DeleteBehavior.NoAction);
            activity.Property(a => a.CreatedAt);
        });

        modelBuilder.Entity<Comment>(comment =>
        {
            comment.HasKey(c => c.Id);
            comment.Property(c => c.Content);
            comment.Property(c => c.CreatedAt);
            comment.HasOne(c => c.Author)
                    .WithMany()
                    .HasForeignKey(c => c.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);

            comment.HasOne(c => c.Project)
                    .WithMany(project => project.Comments)
                    .HasForeignKey(c => c.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);
            comment.HasOne(c => c.Task)
                    .WithMany(task => task.Comments)
                    .HasForeignKey(c => c.TaskId)
                    .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TechStack>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Title);
            entity.Property(s => s.Description);
            entity.Property(s => s.Icon);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
            entity.Property(u => u.Fullname).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Password).IsRequired();
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name);
            entity.Property(p => p.Description);
            entity.Property(p => p.OwnerId);
            entity.HasMany(p=>p.Members).WithMany();
            entity.HasMany(p=>p.TechStack).WithMany();
            entity.Property(p => p.CreatedAt);
        });
    }
}