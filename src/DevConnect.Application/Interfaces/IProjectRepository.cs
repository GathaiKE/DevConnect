using DevConnect.Application.DTOs;
using DevConnect.Domain.Entities;

namespace DevConnect.Application.Interfaces;

public interface IProjectRepository
{
    Task<Project?> GetProjectAsync(Guid id);
    Task<IEnumerable<Project>> GetProjectsAsync();
    Task AddAsync(Project data);
    Task UpdateProjectAsync(Project data);
    Task DeleteAsync(Guid id);
}