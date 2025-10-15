using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Queries.TechStacks;


public class ListTechStacksHandler(ITechStackRepository repository): IRequestHandler<ListTechStacksQuery, IEnumerable<TechStackReadDTO>>
{
    private readonly ITechStackRepository _repository = repository;

    public async Task<IEnumerable<TechStackReadDTO>> Handle(ListTechStacksQuery query, CancellationToken cancellationToken)
    {
        int page = query.Page > 0 ? query.Page : 1;
        int pageSize = query.PageSize > 0 ? query.PageSize : 10;

        IEnumerable<TechStack> records = await _repository.GetTechStacksAsync();
        records = records.Skip((page - 1) * pageSize);
        return records.Select(record => new TechStackReadDTO(record));
    }
}