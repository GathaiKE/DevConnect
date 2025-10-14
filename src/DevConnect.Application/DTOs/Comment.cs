using DevConnect.Domain.Entities;

namespace DevConnect.Application.DTOs;

public class CommentCreateDTO
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Content { get; set; } = string.Empty;
    public Guid AuthorId { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? TaskId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    // public CommentCreateDTO(Comment data)
    // {

    // }
}

public class CommentReadDTO
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Content { get; set; } = string.Empty;
    public User? Author { get; set; }
    public Project? Project { get; set; }
    public TaskItem? Task { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public CommentReadDTO(Comment data)
    {
        Id = data.Id;
        Content = data.Content;
        Author = data.Author;
        Project = data.Project;
        Task = data.Task;
        CreatedAt = data.CreatedAt;
    }
}