namespace DevConnect.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid CreatorId { get; set; }
    public User? Creator { get; set; }
    public ICollection<User> Assignees { get; set; } = [];
    public ICollection<Comment> Comments { get; set; } = [];
    public DateTime? Deadline { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }

    public Guid TaskListId { get; set; }
    public TaskList? TaskList { get; set; }
}