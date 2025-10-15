using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.TechStacks;


public class UpdateTechStackHandler(ITechStackRepository repository): IRequestHandler<UpdateTechStackCommand, TechStackReadDTO>
{
    private readonly ITechStackRepository _repository=repository;

    public async Task<TechStackReadDTO> Handle(UpdateTechStackCommand cmd, CancellationToken cancellationToken)
    {
        TechStack record = await _repository.GetTechStackAsync(cmd.Id) ?? throw new Exception("TechStack not found");

    
        record.Title = cmd.Title ?? record.Title;
        record.Description = cmd.Description ?? record.Description;
        record.Icon = cmd.Icon ?? record.Icon;

        await _repository.UpdateTechStackAsync(record);
        return new TechStackReadDTO(record);
    }
}