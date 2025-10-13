using DevConnect.Application.DTOs;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Projects;

public class CreateProjectCommand: IRequest<ProjectDTO>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid OwnerId { get; set; }=Guid.Empty;
    public User? Owner { get; set; }
    public ICollection<User> Members { get; set; } = [];
    public ICollection<Comment> Comments { get; set; } = [];
    public ICollection<TechStack> TechStack { get; set; } =[];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}