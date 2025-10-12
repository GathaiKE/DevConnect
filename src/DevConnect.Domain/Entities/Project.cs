namespace DevConnect.Domain.Entities;

public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid OwnerId { get; set; } = Guid.Empty;
    public User? Owner { get; set; }
    public ICollection<User> Members { get; set; } = [];
    public ICollection<Comment> Comments { get; set; } = [];
    public ICollection<TechStack> TechStack { get; set; } =[];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}