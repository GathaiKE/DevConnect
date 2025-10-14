using DevConnect.Application.DTOs;
using MediatR;

namespace DevConnect.Application.Queries.Projects;


public class ListProjectsQuery: IRequest<IEnumerable<ProjectReadDTO>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}