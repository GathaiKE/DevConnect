using DevConnect.Application.DTOs;
using DevConnect.Domain.Enums;
using MediatR;

namespace DevConnect.Application.Commands.Users;

public class CreateUserCommand : IRequest<MutateUserDTO>
{
    public string Fullname { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Member;
}