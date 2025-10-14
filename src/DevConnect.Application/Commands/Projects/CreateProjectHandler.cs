using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Projects;

public  class CreateProjectHandler: IRequestHandler<CreateProjectCommand, ProjectReadDTO>
{
    private readonly IProjectRepository _repository;


    public CreateProjectHandler(IProjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProjectReadDTO> Handle(CreateProjectCommand cmd, CancellationToken cancellationToken)
    {
        Project project = new()
        {
            Name = cmd.Name,
            Description = cmd.Description,
            OwnerId = cmd.OwnerId,
            Members = cmd.Members is not null? [.. cmd.Members.Select(m => new User() { Id = m })]:[],
            Comments = cmd.Comments is not null ? [.. cmd.Comments.Select(c => new Comment() { Id = c })]:[],
            TechStack = cmd.Comments is not null ? [.. cmd.TechStack.Select(s=> new TechStack(){Id=s})]:[]
        };
        
       await _repository.AddAsync(project);
        return new ProjectReadDTO(project);
    }
}