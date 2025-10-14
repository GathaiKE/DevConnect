using DevConnect.Application.DTOs;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Projects;

public class CreateProjectCommand: IRequest<ProjectReadDTO>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid OwnerId { get; set; }=Guid.Empty;
    public ICollection<Guid> Members { get; set; } = [];
    public ICollection<Guid> Comments { get; set; } = [];
    public ICollection<Guid> TechStack { get; set; } =[];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}