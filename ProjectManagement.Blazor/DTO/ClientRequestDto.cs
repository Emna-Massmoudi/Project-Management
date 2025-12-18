namespace ProjectManagement.Blazor.DTO;

public class ClientRequestDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }

    public string Status { get; set; }     // 🔥 OBLIGATOIRE
    public int ClientId { get; set; }

    public int? ProjectId { get; set; }

    public AuthUserDto? Client { get; set; } 
}
