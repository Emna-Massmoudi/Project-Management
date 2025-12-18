namespace ProjectManagement.Blazor.DTO;

public class AdminDashboardDto
{
    public int UserCount { get; set; }
    public int ClientCount { get; set; }
    public int CollaboratorCount { get; set; }
    public int ProjectCount { get; set; }
    public int PendingRequestsCount { get; set; }

    public List<ProjectDto> LatestProjects { get; set; }
    public List<ClientRequestDto> LatestRequests { get; set; }
}
