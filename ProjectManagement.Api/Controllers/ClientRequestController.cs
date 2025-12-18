using  ProjectManagement.Api.Repositories;
using ProjectManagement.Api.DTO;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using metier;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientRequestController : ControllerBase
{
    private readonly IClientRequestRepository _reqRepo;
    private readonly IUserRepository _userRepo;
    private readonly IProjectRepository _projectRepo;

    public ClientRequestController(
        IClientRequestRepository reqRepo,
        IUserRepository userRepo,
        IProjectRepository projectRepo)
    {
        _reqRepo = reqRepo;
        _userRepo = userRepo;
        _projectRepo = projectRepo;
    }

    // CLIENT — envoyer une demande
    [Authorize(Roles = "Client")]
    [HttpPost]
    public async Task<IActionResult> CreateRequest(ClientRequest req)
    {
        var client = await _userRepo.GetByIdAsync(req.ClientId);
        if (client == null) return BadRequest("Client does not exist");

        req.Status = "Pending";

        await _reqRepo.AddAsync(req);
        return Ok(req);
    }

    // CLIENT — voir ses demandes
    [Authorize(Roles = "Client")]
    [HttpGet("client/{clientId}")]
    public async Task<IActionResult> GetClientRequests(int clientId)
    {
        var result = await _reqRepo.GetByClientIdAsync(clientId);
        return Ok(result);
    }

    // ADMIN — voir demandes en attente
    [Authorize(Roles = "Admin")]
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        var requests = await _reqRepo.GetPendingAsync();

        var dto = requests.Select(r => new ClientRequestDto
        {
            Id = r.Id,
            Title = r.Title,
            Description = r.Description,
            Status = r.Status,
            ClientId = r.ClientId,

            Client = r.Client == null ? null : new AuthUserDto
            {
                Id = r.Client.Id,
                FullName = r.Client.FullName,
                Email = r.Client.Email,
                Role = r.Client.Role
            }
        });

        return Ok(dto);
    }


    // ADMIN — accepter demande → créer projet
    // ADMIN — accepter demande → créer projet
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/accept")]
    public async Task<IActionResult> Accept(int id)
    {
        var req = await _reqRepo.GetByIdAsync(id);
        if (req == null)
            return NotFound();

        // 🔁 mise à jour de la demande
        req.Status = "Accepted";

        // ✅ création du projet (SANS status / progress)
        var project = new Project
        {
            Name = req.Title,
            Description = req.Description,
            ClientId = req.ClientId
        };

        await _projectRepo.AddAsync(project);

        // 🔗 lier la demande au projet
        req.ProjectId = project.Id;
        await _reqRepo.UpdateAsync(req);

        return Ok(new
        {
            message = "Request accepted",
            projectId = project.Id
        });
    }


    // ADMIN — refuser demande
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/reject")]
    public async Task<IActionResult> Reject(int id)
    {
        var req = await _reqRepo.GetByIdAsync(id);
        if (req == null) return NotFound();

        req.Status = "Rejected";
        await _reqRepo.UpdateAsync(req);

        return Ok("Request rejected");
    }
}
