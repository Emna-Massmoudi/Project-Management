using metier;

namespace ProjectManagement.Api.Repositories;


public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetByProjectIdAsync(int projectId);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<List<TaskItem>> GetByUserIdAsync(int userId);
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task UpdateStatusAsync(int taskId, TaskState status);

    Task AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(int id);
}
