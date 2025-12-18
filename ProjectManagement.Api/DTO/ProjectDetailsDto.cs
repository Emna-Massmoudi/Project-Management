namespace ProjectManagement.Api.DTO
{
    public class ProjectDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public string Status { get; set; }
        public int Progress { get; set; }

        public string? ClientName { get; set; }
        public string? AssignedUserName { get; set; }

        public List<TaskDto> Tasks { get; set; } = new();
    }

}
