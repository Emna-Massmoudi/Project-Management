using API.Data;
using metier;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagement.Api.Repositories;


public class TaskRepository : ITaskRepository
{
    private readonly ApplicationContext _context;

    public TaskRepository(ApplicationContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return await _context.TaskItems
            .Include(t => t.Project)
            .Include(t => t.AssignedUser) 
            .ToListAsync();
    }


    public async Task<IEnumerable<TaskItem>> GetByProjectIdAsync(int projectId)
    {
        return await _context.TaskItems
    .Include(t => t.Project)        
    .Include(t => t.AssignedUser)
    .Where(t => t.ProjectId == projectId)
    .ToListAsync();
    }

    public async Task<List<TaskItem>> GetByUserIdAsync(int userId)
    {
        return await _context.TaskItems
            .Where(t => t.AssignedUserId == userId)
            .Include(t => t.Project)
            .ToListAsync();
    }




    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.TaskItems
            .Include(t => t.Project)
            .Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == id);
    }


    public async Task AddAsync(TaskItem task)
    {
        await _context.TaskItems.AddAsync(task);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TaskItem task)
    {
        _context.TaskItems.Update(task);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _context.TaskItems.FindAsync(id);
        if (task != null)
        {
            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
    public async Task UpdateStatusAsync(int taskId, TaskState status)
    {
        var task = await _context.TaskItems.FindAsync(taskId);
        if (task == null)
            return;

        task.Status = status;
        await _context.SaveChangesAsync();
    }
    


}
