using DevConnect.Domain.Enums;

namespace DevConnect.Application.DTOs;

public class UserDTO
{
    public Guid Id { get; set; }
    public string Fullname { get; set; } = string.Empty;
    public string Username { set; get; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.member;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}