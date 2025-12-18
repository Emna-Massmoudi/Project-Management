using metier;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Api.DTO;
using ProjectManagement.Api.Repositories;
using System.Security.Claims;

namespace API.Controllers
{
    [ApiController]
    [Route("api/task-comments")]
    [Authorize(Roles = "Admin,Collaborator")]
    public class TaskCommentController : ControllerBase
    {
        private readonly ITaskCommentRepository _repo;

        public TaskCommentController(ITaskCommentRepository repo)
        {
            _repo = repo;
        }

        // 🔹 GET commentaires d’une tâche
        [HttpGet("task/{taskId}")]
        public async Task<IActionResult> GetByTask(int taskId)
        {
            var comments = await _repo.GetByTaskIdAsync(taskId);

            var result = comments.Select(c => new TaskCommentDto
            {
                Id = c.Id,
                TaskItemId = c.TaskItemId,
                UserId = c.UserId,
                UserName = c.User!.FullName,
                Message = c.Message,
                CreatedAt = c.CreatedAt
            });

            return Ok(result);
        }

        // 🔹 POST commentaire
        [HttpPost]
        public async Task<IActionResult> Add(CreateTaskCommentDto dto)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var comment = new TaskComment
            {
                TaskItemId = dto.TaskItemId,
                UserId = userId,
                Message = dto.Message,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(comment);
            return Ok();
        }

    }
}
