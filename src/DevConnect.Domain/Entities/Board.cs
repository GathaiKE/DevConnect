namespace DevConnect.Domain.Entities;

public class Board
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public ICollection<TaskList> TaskList { get; set; } = [];
}