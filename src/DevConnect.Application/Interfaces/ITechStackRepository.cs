using DevConnect.Domain.Entities;

namespace DevConnect.Application.Interfaces;

public interface ITechStackRepository
{
    Task<TechStack?> GetTechStackAsync(Guid id);
    Task<IEnumerable<TechStack>> GetTechStacksAsync();
    Task AddAsync(TechStack data);
    Task UpdateTechStackAsync(TechStack data);
    Task DeleteAsync(Guid id);
}