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

        var token = _jwt.GenerateToken(user);
        return new LoginSuccessDTO(token);
    }
}