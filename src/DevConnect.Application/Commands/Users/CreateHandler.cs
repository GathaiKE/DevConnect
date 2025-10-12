using System.Security.Cryptography;
using System.Text;
using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Users;

public class CreateUserCommandHandller: IRequestHandler<CreateUserCommand, MutateUserDTO>
{
    private readonly IUserRepository _userRepo;

    public CreateUserCommandHandller(IUserRepository repo)
    {
        _userRepo = repo;
    }

    public async Task<MutateUserDTO> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        string hashedPassword = HashPassword(request.Password);

        User? user = new()
        {
            Username = request.Username,
            Fullname = request.Fullname,
            Email = request.Email,
            Password = hashedPassword,
            Role = request.Role
        };

        await _userRepo.AddAsync(user);

        return new MutateUserDTO()
        {
            Id = user.Id,
            CreatedAt = user.CreatedAt,
            Email = user.Email,
            Fullname = user.Fullname,
            Role = user.Role,
            Username = user.Username
        };
    }
    
    private static string HashPassword(string raw)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToBase64String(bytes);
    }
}