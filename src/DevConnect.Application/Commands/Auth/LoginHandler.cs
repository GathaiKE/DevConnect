using System.Security.Cryptography;
using System.Text;
using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Auth;

public class LoginHandler: IRequestHandler<LoginCommand, LoginSuccessDTO?>
{
    private readonly IUserRepository _repository;
    private readonly IJwtTokenService _jwt;
    public LoginHandler(IUserRepository repo, IJwtTokenService jwt)
    {
        _repository = repo;
        _jwt = jwt;
    }

    public async Task<LoginSuccessDTO?> Handle(LoginCommand cmd, CancellationToken cancellationToken)
    {
        User? user = await _repository.GetUserViaEmailAsync(cmd.Identifier);

        if (user is null)
            return null;

        if(user.Password != HashPassword(cmd.Password))
        {
            return null;
        }

        var token = _jwt.GenerateToken(user);
        return new LoginSuccessDTO(token, new UserDTO(user));
    }

    
    private static string HashPassword(string raw)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToBase64String(bytes);
    }
}