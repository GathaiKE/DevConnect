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

        Project updatedProject = new();

        updatedProject.Name = cmd.Name ?? record.Name;
        updatedProject.Description = cmd.Description ?? record.Description;
        updatedProject.OwnerId = cmd.OwnerId ?? record.Owner!.Id;

        if (cmd.Members is not null)
        {
            updatedProject.Members = [.. cmd.Members.Select(m => new User() { Id = m })];
        }

        if (cmd.Comments is not null)
        {
            updatedProject.Comments = [.. cmd.Comments.Select(c => new Comment() { Id = c })];
        }
        
        if (cmd.TechStack is not null)
        {
            updatedProject.TechStack = [.. cmd.TechStack.Select(s => new TechStack() { Id = s })];
        }

        await _repository.UpdateProjectAsync(updatedProject);
        return new ProjectReadDTO(updatedProject);
    }
}