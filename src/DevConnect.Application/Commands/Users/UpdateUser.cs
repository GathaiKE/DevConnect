using DevConnect.Application.DTOs;
using DevConnect.Domain.Enums;
using MediatR;

namespace DevConnect.Application.Commands.Users;

public class UpdateUserCommand: IRequest<MutateUserDTO>
{
    public Guid Id { get; set; }
    public string? Fullname { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public UserRole? Role { get; set; }
}