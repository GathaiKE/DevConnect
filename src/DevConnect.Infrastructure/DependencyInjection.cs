using DevConnect.Application.Interfaces;
using DevConnect.Infrastructure.Data;
using DevConnect.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using DevConnect.Infrastructure.Services;

namespace DevConnect.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection"))
        );

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ITechStackRepository, TechStackRepository>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        return services;
    }
}