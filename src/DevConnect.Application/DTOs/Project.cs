using DevConnect.Domain.Entities;

namespace DevConnect.Application.DTOs;

public class ProjectDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid OwnerId { get; set; }
    public User? Owner { get; set; }
    public ICollection<User> Members { get; set; } = [];
    public ICollection<Comment> Comments { get; set; } = [];
    public ICollection<TechStack> TechStack { get; set; } =[];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ProjectDTO(Project project)
        {
            Id = project.Id;
            Name = project.Name;
            Description = project.Description;
            OwnerId = project.OwnerId;
            Owner = project.Owner;
            Members = project.Members ?? new List<User>();
            Comments = project.Comments ?? new List<Comment>();
            TechStack = project.TechStack ?? new List<TechStack>();
            CreatedAt = project.CreatedAt;
        }
}