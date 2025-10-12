using DevConnect.Application.DTOs;
using MediatR;

namespace DevConnect.Application.Queries.Users;

public class GetUserByIdQuery: IRequest<UserDTO?>
{
    public Guid Id { get; set; }
}