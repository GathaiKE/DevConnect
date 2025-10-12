using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using MediatR;

namespace DevConnect.Application.Queries.Users;

public class RetrieveUserQueryHandler : IRequestHandler<RetrieveUser, UserDTO?>
{
    private readonly IUserRepository _userRepo;

    public RetrieveUserQueryHandler(IUserRepository repo)
    {
        _userRepo = repo;
    }

    public async Task<UserDTO?> Handle(RetrieveUser query, CancellationToken cancellationToken)
    {
        var user = await  _userRepo.GetUserAsync(query.Id);

        if (user == null)
            return null;

        return new UserDTO()
        {
            Id = user.Id,
            CreatedAt = user.CreatedAt,
            Email = user.Email,
            Fullname = user.Fullname,
            Username = user.Username,
            Role = user.Role.ToString()
        };
    }
}