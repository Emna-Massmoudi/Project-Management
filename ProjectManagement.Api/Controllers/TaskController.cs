using metier;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Api.DTO;
using ProjectManagement.Api.Repositories;
using System.Security.Claims;

[ApiController]
[Route("api/task")]
public class TaskController : ControllerBase
{
    private readonly ITaskRepository _taskRepo;

    public TaskController(ITaskRepository taskRepo)
    {
        _taskRepo = taskRepo;
    }

    // =====================================================
    // 🔹 ADMIN + COLLAB — récupérer une tâche par ID
    // =====================================================
    [Authorize(Roles = "Admin,Collaborator")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _taskRepo.GetByIdAsync(id);
        if (task == null)
            return NotFound();

        // 🔐 Sécurité : un collaborateur ne voit QUE ses tâches
        if (User.IsInRole("Collaborator"))
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (task.AssignedUserId != userId)
                return Forbid();
        }

        return Ok(new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            ProjectId = task.ProjectId,
            ProjectName = task.Project?.Name,
            AssignedUserId = task.AssignedUserId,
            Status = task.Status,          // ✅ enum
            Progress = task.Progress
        });
    }

    // =====================================================
    // 🔹 COLLAB — ses propres tâches
    // =====================================================
    [Authorize(Roles = "Collaborator")]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyTasks()
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var tasks = await _taskRepo.GetByUserIdAsync(userId);

        var result = tasks.Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            ProjectName = t.Project?.Name,
            Status = t.Status,              // ✅ enum
            Progress = t.Progress
        });

        return Ok(result);
    }

    // =====================================================
    // 🔹 ADMIN — toutes les tâches
    // =====================================================
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await _taskRepo.GetAllAsync();

        var result = tasks.Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            ProjectId = t.ProjectId,
            ProjectName = t.Project?.Name,
            AssignedUserId = t.AssignedUserId,
            AssignedUserName = t.AssignedUser != null
                ? t.AssignedUser.FullName
                : null,
            Status = t.Status,              
            Progress = t.Progress
        });

        return Ok(result);
    }

    // =====================================================
    // 🔹 COLLAB — mise à jour du statut
    // =====================================================
    [Authorize(Roles = "Collaborator")]
    [HttpPut("update-status")]
    public async Task<IActionResult> UpdateStatus(UpdateTaskStatusDto dto)
    {
        var task = await _taskRepo.GetByIdAsync(dto.TaskId);
        if (task == null)
            return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (task.AssignedUserId != userId)
            return Forbid();

        // ✅ Statut
        task.Status = dto.Status;

        // 🔁 Progress auto selon le statut
        task.Progress = dto.Status switch
        {
            TaskState.ToDo => 0,

            TaskState.InProgress =>
                task.Progress is < 10 or > 70 ? 30 : task.Progress,

            TaskState.AlmostDone =>
                task.Progress is < 80 or > 99 ? 90 : task.Progress,

            TaskState.Done => 100,

            _ => task.Progress
        };

        await _taskRepo.UpdateAsync(task);
        return Ok();
    }
    [Authorize]
    [HttpGet("project/{projectId:int}/progress")]
    public async Task<IActionResult> GetProjectProgress(int projectId)
    {
        var tasks = await _taskRepo.GetByProjectIdAsync(projectId);

        if (tasks == null || !tasks.Any())
            return Ok(0);

        var avg = (int)tasks.Average(t => t.Progress);
        return Ok(avg);
    }
    // =====================================================
    // 🔹 ADMIN — créer une tâche
    // =====================================================
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateTask(TaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            ProjectId = dto.ProjectId,
            AssignedUserId = dto.AssignedUserId,
            Status = TaskState.ToDo,
            Progress = 0
        };

        await _taskRepo.AddAsync(task);

        return Ok(task);
    }


}
