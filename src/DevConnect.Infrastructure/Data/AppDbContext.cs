using Microsoft.EntityFrameworkCore;
using DevConnect.Domain.Entities;

namespace DevConnect.Infrastructure.Data;

public class AppDbContext : DbContext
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

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<TaskList>(list =>
        {
            list.HasKey(l => l.Id);
            list.Property(l => l.Title).IsRequired().HasMaxLength(100);
            list.Property(l => l.Description).HasMaxLength(500);
            list.HasMany(l => l.Tasks).WithOne(t => t.TaskList);
            list.HasOne(l => l.Board)
                .WithMany(l => l.TaskList)
                .HasForeignKey(l => l.BoardId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity<TaskItem>(item =>
        {
            item.HasKey(i => i.Id);
            item.Property(i => i.Title).HasMaxLength(100).IsRequired();
            item.Property(i => i.Description).HasMaxLength(500);
            item.Property(i => i.Deadline);
            item.Property(i => i.CreatedAt);
            item.Property(i => i.UpdatedAt);
            item.HasOne(i => i.Creator)
                .WithMany()
                .HasForeignKey(i => i.CreatorId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            item.HasMany(i => i.Assignees).WithMany();
            item.HasMany(i => i.Comments)
                .WithOne(i => i.Task)
                .HasForeignKey(i => i.TaskId)
                .OnDelete(DeleteBehavior.Restrict);
            item.HasOne(i => i.TaskList)
                .WithMany(i => i.Tasks)
                .HasForeignKey(i => i.TaskListId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity<Notification>(not =>
        {
            not.HasKey(n => n.Id);
            not.Property(n => n.Title).HasMaxLength(100).IsRequired();
            not.Property(n => n.CreatedAt);
            not.Property(n => n.Description).HasMaxLength(500);
            not.Property(n => n.Type).HasConversion<string>().IsRequired();
        });

        modelBuilder.Entity<Board>(board =>
        {
            board.HasKey(b => b.Id);
            board.Property(b => b.Title).HasMaxLength(500).IsRequired();
            board.HasMany(b => b.TaskList)
                .WithOne(b => b.Board)
                .HasForeignKey(b => b.BoardId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ActivityLog>(activity =>
        {
            activity.HasKey(a => a.Id);
            activity.Property(a => a.Type)
                    .HasConversion<string>()
                    .IsRequired();
            activity.Property(a => a.Metadata)
                    .HasColumnType("nvarchar(max)");
            activity.Property(a => a.Target).IsRequired();
            activity.Property(a => a.TargetRecordId).IsRequired();
            activity.HasOne(a => a.Executor)
                    .WithMany()
                    .HasForeignKey(a => a.ExecutorId)
                    .OnDelete(DeleteBehavior.NoAction)
                    .IsRequired();
            activity.Property(a => a.CreatedAt);
        });

        modelBuilder.Entity<Comment>(comment =>
        {
            comment.HasKey(c => c.Id);
            comment.Property(c => c.Content).HasMaxLength(500);
            comment.Property(c => c.CreatedAt);
            comment.HasOne(c => c.Author)
                    .WithMany()
                    .HasForeignKey(c => c.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

            comment.HasOne(c => c.Project)
                    .WithMany(project => project.Comments)
                    .HasForeignKey(c => c.ProjectId)
                    .OnDelete(DeleteBehavior.Restrict);
            comment.HasOne(c => c.Task)
                    .WithMany(task => task.Comments)
                    .HasForeignKey(c => c.TaskId)
                    .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TechStack>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Title).HasMaxLength(100);
            entity.Property(s => s.Description).HasMaxLength(500);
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
            entity.Property(p => p.Name).HasMaxLength(200).IsRequired();
            entity.Property(p => p.Description).HasMaxLength(1000);
            entity.HasOne(p => p.Owner)
                    .WithMany()
                    .HasForeignKey(i => i.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();
            entity.HasMany(p => p.Members).WithMany();
            entity.HasMany(p => p.TechStack).WithMany();
            entity.Property(p => p.CreatedAt);
        });
    }
}

