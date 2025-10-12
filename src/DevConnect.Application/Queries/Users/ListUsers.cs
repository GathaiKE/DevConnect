using DevConnect.Application.DTOs;
using MediatR;

namespace DevConnect.Application.Queries.Users;

public class ListUsers: IRequest<IEnumerable<UserDTO>>
{
    public int Page { get; set; }=1;
    public int PageSize { get; set; } =10; 
}