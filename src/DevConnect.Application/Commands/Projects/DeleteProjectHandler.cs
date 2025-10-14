using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Projects;


public class DeleteProjectHandler: IRequestHandler<DeleteProjectCommmand, Unit>
{
    private readonly IProjectRepository _repository;

    public DeleteProjectHandler(IProjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(DeleteProjectCommmand cmd, CancellationToken cancellationToken)
    {
        Project? record = await _repository.GetProjectAsync(cmd.Id);

        if (record == null)
            throw new Exception("Project not found");

        await _repository.DeleteAsync(record.Id);
        return Unit.Value;
    }
}