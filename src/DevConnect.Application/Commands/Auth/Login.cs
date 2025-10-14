using MediatR;

namespace DevConnect.Application.Commands.Auth;

public class LoginCommand: IRequest<LoginSuccessDTO>
{
    public string Identifier { get; set; }=string.Empty;
    public string Password { get; set; }=string.Empty;
}