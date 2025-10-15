using DevConnect.Application.DTOs;
using MediatR;

namespace DevConnect.Application.Queries.TechStacks;

public class RetrieveTechStackQuery(Guid id) : IRequest<TechStackReadDTO?>
{
    public Guid Id { get; set; } = id;
}