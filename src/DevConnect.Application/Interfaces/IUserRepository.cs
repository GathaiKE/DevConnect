using DevConnect.Domain.Entities;

namespace DevConnect.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetUserAsync(Guid id);
    Task<IEnumerable<User>> GetUsers();
    Task AddAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(Guid id);
    Task<User?> GetUserViaEmailAsync(string email);
}