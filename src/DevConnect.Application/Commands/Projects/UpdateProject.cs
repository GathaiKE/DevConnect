using DevConnect.Application.DTOs;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Projects;

public class UpdateProjectCommand: IRequest<ProjectReadDTO>
{
    public Guid Id { get; set; }
     public string? Name { get; set; }
    public string? Description { get; set; }
    public Guid? OwnerId { get; set; }
    public ICollection<Guid>? Members { get; set; }
    public ICollection<Guid>? Comments { get; set; }
    public ICollection<Guid>? TechStack { get; set; }
}