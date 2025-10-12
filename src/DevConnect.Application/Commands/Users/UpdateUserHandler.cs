using System.Security.Cryptography;
using System.Text;
using System.Text.Unicode;
using DevConnect.Application.DTOs;
using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using MediatR;

namespace DevConnect.Application.Commands.Users;


public class UpdateUserCommandHandler:IRequestHandler<UpdateUserCommand, MutateUserDTO>
{
    private readonly IUserRepository _repository;


    public UpdateUserCommandHandler(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<MutateUserDTO> Handle(UpdateUserCommand cmd, CancellationToken cancellationToken)
    {
        User? record = await _repository.GetUserAsync(cmd.Id);
        if (record == null)
            throw new Exception("User not found");

        if (cmd.Fullname != null) record.Fullname = cmd.Fullname;
        if (cmd.Username != null) record.Username = cmd.Username;
        if (cmd.Email != null) record.Email = cmd.Email;
        if (cmd.Password != null) record.Password = HashPassword(cmd.Password);
        if (cmd.Role.HasValue) record.Role = cmd.Role.Value;

        await _repository.UpdateAsync(record);

        return new MutateUserDTO()
        {
            Id = record.Id,
            CreatedAt = record.CreatedAt,
            Email = record.Email,
            Fullname = record.Fullname,
            Role = record.Role,
            Username = record.Username
        };
    }

    private static string HashPassword(string raw)
    {
        var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToBase64String(bytes);
    }
}