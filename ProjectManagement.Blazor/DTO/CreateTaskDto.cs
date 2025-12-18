namespace ProjectManagement.Blazor.DTO
{
    public class CreateTaskDto
    {
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public int? AssignedUserId { get; set; }  // 🔥 ajout
    }

}
