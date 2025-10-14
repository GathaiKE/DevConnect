using DevConnect.Domain.Entities;

public class LoginSuccessDTO
{
    public string? Token { get; set; }
    public string message { get; set; } = "Login successful";
    public User? user { get; set; }

    public LoginSuccessDTO(string token)
    {
        Token = token;
    }
}