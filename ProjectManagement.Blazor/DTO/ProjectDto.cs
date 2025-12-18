using ProjectManagement.Blazor.Services;

namespace ProjectManagement.Blazor.DTO;

public class ProjectDto
{
    public int Id { get; set; }

    public string Name { get; set; }
    public string Description { get; set; }

    public int ClientId { get; set; }
    public UserDto Client { get; set; }

    public int? AssignedUserId { get; set; }
    public UserDto? AssignedUser { get; set; }

    public string Status { get; set; }
    public int Progress { get; set; }
    public bool HasTasks { get; set; }


    public List<TaskDto> Tasks { get; set; } = new();
}
