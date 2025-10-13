using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Queries.Projects;


public class RetrieveProjectHandler: IRequestHandler<RetrieveProjectQuery, ProjectDTO?>
{
    private readonly IProjectRepository _repository;

    public RetrieveProjectHandler(IProjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProjectDTO?> Handle(RetrieveProjectQuery query,CancellationToken cancellationToken)
    {
        Project? record = await _repository.GetProjectAsync(query.Id);

        if (record == null)
           return null;

        return new ProjectDTO(record);
    }
}