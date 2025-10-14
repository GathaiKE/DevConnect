using DevConnect.Domain.Entities;

namespace DevConnect.Application.DTOs;

public class TechStackCreateDTO
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }

    // public TechStackCreateDTO(TechStack data)
    // {

    // }
}

public class TechStackReadDTO
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public TechStackReadDTO(TechStack data)
    {
        Id = data.Id;
        Title = data.Title;
        Description = data.Description;
        Icon=data.Icon;
    }
}