using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Queries.Projects;


public class ListProjectsHandler: IRequestHandler<ListProjectsQuery, IEnumerable<ProjectReadDTO>>
{
    private readonly IProjectRepository _repository;

    public ListProjectsHandler(IProjectRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProjectReadDTO>> Handle(ListProjectsQuery query, CancellationToken cancellationToken)
    {
        int page = query.Page > 0 ? query.Page : 1;
        int pageSize = query.PageSize > 0 ? query.PageSize : 10;

        IEnumerable<Project> records = await _repository.GetProjectsAsync();
        records = records.Skip((page - 1) * pageSize);
        return records.Select(record => new ProjectReadDTO(record));
    }
}