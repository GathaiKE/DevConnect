namespace DevConnect.Domain.Entities;

public class TaskList
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid BoardId { get; set; }
    public Board? Board { get; set; }
    public ICollection<TaskItem> Tasks { get; set; } = [];
}