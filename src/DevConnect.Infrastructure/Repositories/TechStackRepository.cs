using DevConnect.Application.Interfaces;
using DevConnect.Domain.Entities;
using DevConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DevConnect.Infrastructure.Repositories;

public class TechStackRepository(AppDbContext context): ITechStackRepository
{
    private AppDbContext _context = context;

    public async Task AddAsync(TechStack TechStack)
    {
        _context.TechStack.Add(TechStack);
        await _context.SaveChangesAsync();
    }


    public async Task UpdateTechStackAsync(TechStack data)
    {
        var existing = await _context.FindAsync<TechStack>(data.Id);
        if (existing is null)
        {
            throw new KeyNotFoundException($"TechStack {data.Id} not found");
        }
        existing.Title = data.Title;
        existing.Description = data.Description;
        existing.Icon = data.Icon;
    
        _context.TechStack.Update(existing);
        await _context.SaveChangesAsync();
    }

    public async Task<TechStack?> GetTechStackAsync(Guid id)
    {
        TechStack? TechStack = await _context.FindAsync<TechStack>(id);

        if (TechStack == null)
            return null;
        return TechStack;
    }

    public async Task<IEnumerable<TechStack>> GetTechStacksAsync()
    {
        IEnumerable<TechStack> TechStacks = await _context.TechStack.ToListAsync();

        return TechStacks;
    }
    public async Task DeleteAsync(Guid id)
    {
        TechStack? record = await _context.TechStack.FindAsync(id);
        if(record is not null)
        {
            _context.TechStack.Remove(record);
            await _context.SaveChangesAsync();
        }
    }
}