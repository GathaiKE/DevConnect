using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.TechStacks;


public class DeleteTechStackHandler: IRequestHandler<DeleteTechStackCommand, Unit?>
{
    private readonly ITechStackRepository _repository;

    public DeleteTechStackHandler(ITechStackRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit?> Handle(DeleteTechStackCommand cmd, CancellationToken cancellationToken)
    {
        TechStack? record = await _repository.GetTechStackAsync(cmd.Id);

        if (record == null)
            return null;

        await _repository.DeleteAsync(record.Id);
        return Unit.Value;
    }
}