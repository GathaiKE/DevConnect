using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Queries.Users;

public class ListUsersQueryHandler: IRequestHandler<ListUsers, IEnumerable<UserDTO>>
{
    private readonly IUserRepository _userRepo;
    public ListUsersQueryHandler(IUserRepository repository)
    {
        _userRepo = repository;
    }

    public async Task<IEnumerable<UserDTO>> Handle(ListUsers query, CancellationToken cancellationToken)
    {
        int page = query.Page > 0 ? query.Page : 1;
        int pageSize = query.PageSize > 0 ? query.PageSize : 10;

        IEnumerable<User> users = await _userRepo.GetUsers();

        users = users.Skip((page - 1) * pageSize).Take(pageSize);

        return users.Select(u => new UserDTO()
        {
            Id = u.Id,
            CreatedAt = u.CreatedAt,
            Email = u.Email,
            Fullname = u.Fullname,
            Role = u.Role.ToString(),
            Username = u.Username
        });
    }
}