using DevConnect.Application.DTOs;
using MediatR;

namespace DevConnect.Application.Queries.Users;

public class RetrieveUser: IRequest<UserDTO?>
{
    public Guid Id { get; set; }

    public RetrieveUser(Guid _id)
    {
        Id = _id;
    }
}