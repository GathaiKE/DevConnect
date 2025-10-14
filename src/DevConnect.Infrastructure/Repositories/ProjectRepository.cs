using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using DevConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DevConnect.Infrastructure.Repositories;

public class ProjectRepository: IProjectRepository
{
    private AppDbContext _context;
    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
    }


    public async Task UpdateProjectAsync(Project data)
    {
        var existing = await _context.Projects
           .Include(p => p.Members)
           .Include(p => p.TechStack)
           .Include(p => p.Comments)
           .FirstOrDefaultAsync(p => p.Id == data.Id);
        if (existing is null)
        {
            throw new KeyNotFoundException($"Project {data.Id} not found");
        }
        existing.Name = data.Name;
        existing.Description = data.Description;
        existing.OwnerId = data.OwnerId;
        existing.CreatedAt = data.CreatedAt;
        existing.Members = data.Members;
        existing.TechStack = data.TechStack;
        existing.Comments = data.Comments;
    
        _context.Projects.Update(existing);
        await _context.SaveChangesAsync();
    }

    public async Task<Project?> GetProjectAsync(Guid id)
    {
        Project? project = await _context.Projects
            .Include(p => p.Owner)
            .Include(p => p.Comments)
            .Include(p => p.Members)
            .Include(p => p.TechStack)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project == null)
            return null;
        return project;
    }

    public async Task<IEnumerable<Project>> GetProjectsAsync()
    {
        IEnumerable<Project> projects = await _context.Projects
            .Include(p=>p.Owner)
            .Include(p=>p.Comments)
            .Include(p=>p.Members)
            .Include(p=>p.TechStack)
            .ToListAsync();

        return projects;
    }
    public async Task DeleteAsync(Guid id)
    {
        Project? record = await _context.Projects.FindAsync(id);
        if(record is not null)
        {
            _context.Projects.Remove(record);
            await _context.SaveChangesAsync();
        }
    }
}