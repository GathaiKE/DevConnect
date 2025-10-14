using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Projects;


public class UpdateProjectHandler: IRequestHandler<UpdateProjectCommand, ProjectReadDTO>
{
    private readonly IProjectRepository _repository;

    public UpdateProjectHandler(IProjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProjectReadDTO> Handle(UpdateProjectCommand cmd, CancellationToken cancellationToken)
    {
        Project record = await _repository.GetProjectAsync(cmd.Id) ?? throw new Exception("Project not found");

        // Project updatedProject = new();
        
        record.Name = cmd.Name ?? record.Name;
        record.Description = cmd.Description ?? record.Description;
        record.OwnerId = cmd.OwnerId ?? record.Owner!.Id;

        if (cmd.Members is not null)
        {
            record.Members = [.. cmd.Members.Select(m => new User() { Id = m })];
        }

        if (cmd.Comments is not null)
        {
            record.Comments = [.. cmd.Comments.Select(c => new Comment() { Id = c })];
        }
        
        if (cmd.TechStack is not null)
        {
            record.TechStack = [.. cmd.TechStack.Select(s => new TechStack() { Id = s })];
        }

        await _repository.UpdateProjectAsync(record);
        return new ProjectReadDTO(record);
    }
}