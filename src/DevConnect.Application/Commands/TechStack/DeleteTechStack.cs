using MediatR;

namespace DevConnect.Application.Commands.TechStacks;

public class DeleteTechStackCommand(Guid id): IRequest<Unit?>
{
    public Guid Id { get; set; } = id;
}