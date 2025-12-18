using System.Text.Json.Serialization;

namespace metier;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } 
    public string Email { get; set; }
    public string PasswordHash { get; set; } 
    public string Role { get; set; }

    [JsonIgnore]
    public List<Project> ProjectsAsClient { get; set; } = new();

    [JsonIgnore]
    public List<Project> ProjectsAsCollaborator { get; set; } = new();


}
