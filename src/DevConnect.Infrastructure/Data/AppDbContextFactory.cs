using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DevConnect.Infrastructure.Data;


public class AppDbContextFactory: IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<AppDbContext>? optionsBuilder = new();
        string? basePath = Path.Combine(Directory.GetCurrentDirectory(), "../DevConnect.Api");
        IConfigurationRoot config = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

        string? connectionString = config.GetConnectionString("DefaultConnection");
        Console.WriteLine($"[DEBUG] Using DB: {connectionString}");
        optionsBuilder.UseSqlServer(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}