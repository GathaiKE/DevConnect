using Microsoft.EntityFrameworkCore;
using DevConnect.Domain.Entities;
using System.Reflection.Metadata;

namespace DevConnect.Infrastructure.Data;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u =>u.Email).IsUnique();
            entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
            entity.Property(u => u.Fullname).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Password).IsRequired();
        });
    }
}