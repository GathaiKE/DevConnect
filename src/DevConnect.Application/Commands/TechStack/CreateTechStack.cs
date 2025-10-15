using DevConnect.Application.DTOs;
using MediatR;

namespace DevConnect.Application.Commands.TechStacks;

public class CreateTechStackCommand : IRequest<TechStackReadDTO>
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
}

