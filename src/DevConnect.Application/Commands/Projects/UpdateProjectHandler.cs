using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Projects;


public class UpdateProjectHandler: IRequestHandler<UpdateProjectCommand, ProjectDTO>
{
    private readonly IProjectRepository _repository;

    public UpdateProjectHandler(IProjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProjectDTO> Handle(UpdateProjectCommand cmd, CancellationToken cancellationToken)
    {
        Project? record = await _repository.GetProjectAsync(cmd.Id);

        if (record == null)
            throw new Exception("user not found");

        record.Name = cmd.Name ?? record.Name;
        record.Description = cmd.Description ?? record.Description;
        record.OwnerId = cmd.OwnerId ?? record.OwnerId;
        record.Members = cmd.Members ?? record.Members;
        record.Comments = cmd.Comments ?? record.Comments;
        record.TechStack = cmd.TechStack ?? record.TechStack;

        await _repository.UpdateProjectAsync(record);
        return new ProjectDTO(record);
    }
}