using System.Collections.Generic;

namespace metier;

public class Project
{
    public int Id { get; set; }

    public string Name { get; set; } = "";
    public string Description { get; set; } = "";

    public int? ClientId { get; set; }
    public User? Client { get; set; }

    public int? AssignedUserId { get; set; }
    public User? AssignedUser { get; set; }

    public int Progress { get; set; }

    
    public List<TaskItem> Tasks { get; set; } = new();

    
    public List<ClientRequest> ClientRequests { get; set; } = new();
}
