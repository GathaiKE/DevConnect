using DevConnect.Domain.Entities;
using DevConnect.Domain.Enums;

namespace DevConnect.Application.DTOs;

public class MutateUserDTO
{
    public Guid Id { get; set; }
    public string Fullname { get; set; } = string.Empty;
    public string Username { set; get; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Member;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class UserDTO
{
    public Guid Id { get; set; }
    public string Fullname { get; set; } = string.Empty;
    public string Username { set; get; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; }="member";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public UserDTO(User user)
    {
        Id = user.Id;
        Fullname = user.Fullname;
        Username = user.Username;
        Email = user.Email;
        Role = user.Role.ToString();
        CreatedAt = user.CreatedAt;
    }
}