using metier;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Api.DTO;
using ProjectManagement.Api.Repositories;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectController(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        // =====================================================
        // 🔹 GET ALL PROJECTS
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _projectRepository.GetAllAsync();

            var list = projects.Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,

                ClientId = p.ClientId ?? 0,
                Client = p.Client != null
                    ? new UserDto
                    {
                        Id = p.Client.Id,
                        FullName = p.Client.FullName
                    }
                    : null,

                AssignedUserId = p.AssignedUserId,
                AssignedUser = p.AssignedUser != null
                    ? new UserDto
                    {
                        Id = p.AssignedUser.Id,
                        FullName = p.AssignedUser.FullName
                    }
                    : null,

                Progress = p.Progress,

                // ============================
                //   Peut-on supprimer ?
                // ============================
                HasTasks = p.Tasks != null && p.Tasks.Any()

            })
            .ToList();

            return Ok(list);
        }



        // =====================================================
        // 🔹 GET PROJECT BY ID (avec tâches)
        // =====================================================
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _projectRepository.GetByIdAsync(id);
            if (project == null)
                return NotFound();

            var dto = new ProjectDetailsDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,

                // ❌ On ne lit plus Status depuis l'entité
                // ✅ On le calcule automatiquement
                Status =
                    project.Progress == 100
                        ? "Done"
                        : project.Progress > 0
                            ? "InProgress"
                            : "Pending",

                Progress = project.Progress,
                ClientName = project.Client?.FullName,
                AssignedUserName = project.AssignedUser?.FullName,

                Tasks = project.Tasks.Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    Progress = t.Progress,
                    AssignedUserName = t.AssignedUser?.FullName
                }).ToList()
            };

            return Ok(dto);
        }

        // =====================================================
        // 🔹 CREATE PROJECT
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> Create(Project project)
        {
            await _projectRepository.AddAsync(project);
            return Ok(project);
        }

        // =====================================================
        // 🔹 UPDATE PROJECT
        // =====================================================
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Project project)
        {
            if (id != project.Id)
                return BadRequest();

            await _projectRepository.UpdateAsync(project);
            return NoContent();
        }

        // =====================================================
        // 🔹 DELETE PROJECT
        // =====================================================
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _projectRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
