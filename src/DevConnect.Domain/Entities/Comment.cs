namespace DevConnect.Domain.Entities;

public  class Comment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Content { get; set; } = string.Empty;
    public Guid AuthorId { get; set; }
    public User? Author { get; set; }
    public Guid? ProjectId { get; set; }
    public Project? Project { get; set; }
    public Guid? TaskId { get; set; }
    public TaskItem? Task { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}