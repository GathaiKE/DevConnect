using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Projects;

public  class CreateProjectHandler: IRequestHandler<CreateProjectCommand, ProjectDTO>
{
    private readonly IProjectRepository _repository;

    public CreateProjectHandler(IProjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProjectDTO> Handle(CreateProjectCommand cmd, CancellationToken cancellationToken)
    {
        Project? record = new()
        {
            Comments = cmd.Comments,
            Description = cmd.Description,
            Members = cmd.Members,
            Name = cmd.Name,
            Owner = cmd.Owner,
            OwnerId = cmd.OwnerId
        };


        await _repository.AddAsync(record);
        return new ProjectDTO(record);
    }
}