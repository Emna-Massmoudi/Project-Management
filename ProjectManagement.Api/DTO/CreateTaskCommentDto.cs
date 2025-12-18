namespace ProjectManagement.Api.DTO
{
    public class CreateTaskCommentDto
    {
        public int TaskItemId { get; set; }
        public string Message { get; set; }
    }
}
