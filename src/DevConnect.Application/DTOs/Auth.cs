using DevConnect.Application.DTOs;
using DevConnect.Domain.Entities;

public class LoginSuccessDTO
{
    public string? Token { get; set; }
    public string message { get; set; } = "Login Success";
    public UserDTO? User { get; set; }

    public LoginSuccessDTO(string token, UserDTO dto)
    {
        Token = token;
        User = dto;
    }
}