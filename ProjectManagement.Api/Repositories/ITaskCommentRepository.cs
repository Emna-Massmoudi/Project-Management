using metier;

namespace ProjectManagement.Api.Repositories
{
    public interface ITaskCommentRepository
    {
        Task<List<TaskComment>> GetByTaskIdAsync(int taskId);
        Task AddAsync(TaskComment comment);
    }
}
