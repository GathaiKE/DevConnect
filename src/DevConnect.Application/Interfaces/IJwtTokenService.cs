using DevConnect.Domain.Entities;

namespace DevConnect.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}