using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Users;

public class DeleteUserHandler: IRequestHandler<DeleteUserCommand, Unit>
{
    private readonly IUserRepository _repository;

    public DeleteUserHandler(IUserRepository repo)
    {
        _repository = repo;
    }

    public async Task<Unit> Handle(DeleteUserCommand cmd, CancellationToken cancellationToken)
    {
        User? record = await _repository.GetUserAsync(cmd.Id);
        if (record == null)
            throw new KeyNotFoundException("User does not exist");

        await _repository.DeleteAsync(record.Id);
        return Unit.Value;
    }
}