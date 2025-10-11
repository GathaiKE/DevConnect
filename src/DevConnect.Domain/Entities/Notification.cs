namespace DevConnect.Domain.Entities;

public enum NotificationType
{
    system,
    comment,
    deadline
}
public class Notification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public NotificationType Type { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}