using metier;
namespace ProjectManagement.Api.DTO
   
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";

        public int ProjectId { get; set; }
        public string? ProjectName { get; set; }

        public TaskState Status { get; set; }
        public int Progress { get; set; }

        public int? AssignedUserId { get; set; }
        public string? AssignedUserName { get; set; }
    }
}
