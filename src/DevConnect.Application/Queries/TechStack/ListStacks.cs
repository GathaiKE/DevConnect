using DevConnect.Application.DTOs;
using MediatR;

namespace DevConnect.Application.Queries.TechStacks;


public class ListTechStacksQuery: IRequest<IEnumerable<TechStackReadDTO>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}