using DevConnect.Domain.Entities;

namespace DevConnect.Application.DTOs;
public class ProjectCreateDTO
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid OwnerId { get; set; }
    public ICollection<Guid> MemberIds { get; set; } = [];
    public ICollection<Guid> CommentIds { get; set; } = [];
    public ICollection<Guid> TechStackIds { get; set; } = [];
}

public class ProjectReadDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid OwnerId { get; set; }
    public UserDTO? Owner { get; set; }
    public IEnumerable<UserDTO> Members { get; set; } = [];
    public IEnumerable<CommentReadDTO> Comments { get; set; } = [];
    public IEnumerable<TechStackReadDTO> TechStack { get; set; } = [];
    public DateTime CreatedAt { get; set; }

    public ProjectReadDTO(Project project)
    {
        Id = project.Id;
        Name = project.Name;
        Description = project.Description;
        OwnerId = project.OwnerId;
        Owner = project.Owner is not null ? new UserDTO(project.Owner) : null;
        Members = project.Members.Select(m => new UserDTO(m));
        Comments = project.Comments.Select(c => new CommentReadDTO(c));
        TechStack = project.TechStack.Select(s => new TechStackReadDTO(s));
        CreatedAt = project.CreatedAt;
    }
}

