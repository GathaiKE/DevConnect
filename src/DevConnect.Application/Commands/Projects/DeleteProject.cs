using MediatR;

namespace DevConnect.Application.Commands.Projects;

public class DeleteProjectCommmand: IRequest<Unit?>
{
    public Guid Id { get; set; }

    public DeleteProjectCommmand(Guid id)
    {
        Id = id;
    }
}