using API.Data;
using metier;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagement.Api.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationContext _context;

    public ProjectRepository(ApplicationContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Project>> GetAllAsync()
    {
        return await _context.Projects
            .Include(p => p.Client)
            .Include(p => p.AssignedUser)
            .ToListAsync();
    }

    public async Task<Project?> GetByIdAsync(int id)
    {
        return await _context.Projects
            .Include(p => p.Client)
            .Include(p => p.AssignedUser)
            .Include(p => p.Tasks)
                .ThenInclude(t => t.AssignedUser)
            .Include(p => p.Tasks)
                .ThenInclude(t => t.Comments)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Project project)
    {
        await _context.Projects.AddAsync(project);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Project project)
    {
        _context.Projects.Update(project);
        await _context.SaveChangesAsync();
    }

    // 🔥 SUPPRESSION RÉELLE (PROJET + LIENS)
    public async Task DeleteAsync(int id)
    {
        // Vérifier si le projet existe
        var project = await _context.Projects
            .Include(p => p.Tasks)
            .Include(p => p.ClientRequests)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project == null)
            return;

        // ❌ BLOQUER si tâches liées
        if (project.Tasks != null && project.Tasks.Any())
            throw new InvalidOperationException(
                "Impossible de supprimer ce projet : il contient des tâches assignées."
            );

       

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
    }


}