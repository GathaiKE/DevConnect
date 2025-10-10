namespace DevConnect.Domain.Entities;

public class User
{
    public Guid Id { set; get; } = Guid.NewGuid();
    public string Fullname { get; set; } = string.Empty;
    public string Username { set; get; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "Member";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}