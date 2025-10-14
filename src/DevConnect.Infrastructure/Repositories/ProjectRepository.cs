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
        _context.Projects.Update(data);
        await _context.SaveChangesAsync();
    }

      public async Task<Project?> GetProjectAsync(Guid id)
    {
        Project? project = await _context.Projects.FindAsync(id);
                
        if (project == null)
            return null;
        return project;
    }

    public async Task<IEnumerable<Project>> GetProjectsAsync()
    {
        IEnumerable<Project> projects = await _context.Projects.ToListAsync();

        return projects;
    }
    public async Task DeleteAsync(Guid id)
    {
        Project? record = await _context.Projects.FindAsync(id);
        if(record != null)
        {
            _context.Projects.Remove(record);
            await _context.SaveChangesAsync();
        }
    }
}