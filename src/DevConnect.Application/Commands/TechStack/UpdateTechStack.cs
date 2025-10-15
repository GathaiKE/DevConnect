using DevConnect.Application.DTOs;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.TechStacks;

public class UpdateTechStackCommand: IRequest<TechStackReadDTO>
{
    public Guid Id { get; set; }
     public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Icon { get; set; }
}