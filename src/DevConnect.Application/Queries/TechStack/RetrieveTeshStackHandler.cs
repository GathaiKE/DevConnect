using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Queries.TechStacks;

public class RetrieveTechStackHandler(ITechStackRepository repository): IRequestHandler<RetrieveTechStackQuery, TechStackReadDTO?>
{
    private readonly ITechStackRepository _repository = repository;

    public async Task<TechStackReadDTO?> Handle(RetrieveTechStackQuery query,CancellationToken cancellationToken)
    {
        TechStack? record = await _repository.GetTechStackAsync(query.Id);

        if (record == null)
           return null;

        return new TechStackReadDTO(record);
    }
}