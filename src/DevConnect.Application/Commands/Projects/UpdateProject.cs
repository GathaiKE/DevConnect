using DevConnect.Application.DTOs;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Projects;

public class UpdateProjectCommand: IRequest<ProjectDTO>
{
    public Guid Id { get; set; }
     public string? Name { get; set; }
    public string? Description { get; set; }
    public Guid? OwnerId { get; set; }
    public User? Owner { get; set; }
    public ICollection<User>? Members { get; set; }
    public ICollection<Comment>? Comments { get; set; }
    public ICollection<TechStack>? TechStack { get; set; }
}