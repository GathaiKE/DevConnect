namespace DevConnect.Domain.Entities;

public enum ActivityType
{
    Created,
    Updated,
    Deleted,
    Commented,
    Assigned,
    Completed,
    Login,
    Logout
}

public class ActivityLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public ActivityType Type { get; set; }
    public Guid ExecutorId { get; set; }
    public User? Executor { get; set; }
    public Guid TargetRecordId { get; set; }
    public string Target { get; set; } = string.Empty;
    public string? Metadata { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}