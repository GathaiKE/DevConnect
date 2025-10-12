using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using MediatR;

namespace DevConnect.Application.Queries.Users;

public class UserQueryHandler : IRequest<UserDTO>
{
    private readonly IUserRepository _userRepo;

    public UserQueryHandler(IUserRepository repo)
    {
        _userRepo = repo;
    }

    public async Task<UserDTO?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        var user = await  _userRepo.GetUserAsync(query.Id);

        if (user != null)
        {
            return new UserDTO()
            {
                Id = user.Id,
                CreatedAt = user.CreatedAt,
                Email = user.Email,
                Fullname = user.Fullname,
                Username = user.Username,
                Role = user.Role
            };
        }
        return new UserDTO();
    }
}