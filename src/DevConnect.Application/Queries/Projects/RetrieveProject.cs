using DevConnect.Application.DTOs;
using MediatR;

namespace DevConnect.Application.Queries.Projects;

public class RetrieveProjectQuery: IRequest<ProjectReadDTO>
{
    public Guid Id { get; set; }

    public  RetrieveProjectQuery(Guid id)
    {
        Id = id;
    }
}