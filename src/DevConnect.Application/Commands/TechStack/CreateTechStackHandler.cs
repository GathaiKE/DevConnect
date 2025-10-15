using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.TechStacks;

public  class CreateTechStackHandler(ITechStackRepository repository) : IRequestHandler<CreateTechStackCommand, TechStackReadDTO>
{
    private readonly ITechStackRepository _repository = repository;

    public async Task<TechStackReadDTO> Handle(CreateTechStackCommand cmd, CancellationToken cancellationToken)
    {
        TechStack TechStack = new()
        {
            Title = cmd.Title,
            Description = cmd.Description,
            Icon = cmd.Icon
        };
        
       await _repository.AddAsync(TechStack);
        return new TechStackReadDTO(TechStack);
    }
}