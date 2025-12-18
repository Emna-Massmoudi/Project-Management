using metier;
namespace ProjectManagement.Api.DTO
{
    public class UpdateTaskStatusDto
    {
        public int TaskId { get; set; }
        public TaskState Status { get; set; }
    }

}
