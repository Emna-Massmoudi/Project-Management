using API.Data;
using metier;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagement.Api.Repositories
{
    public class TaskCommentRepository : ITaskCommentRepository
    {
        private readonly ApplicationContext _context;

        public TaskCommentRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<List<TaskComment>> GetByTaskIdAsync(int taskId)
        {
            return await _context.TaskComments
                .Include(c => c.User)
                .Where(c => c.TaskItemId == taskId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(TaskComment comment)
        {
            await _context.TaskComments.AddAsync(comment);
            await _context.SaveChangesAsync();
        }

    }
}
