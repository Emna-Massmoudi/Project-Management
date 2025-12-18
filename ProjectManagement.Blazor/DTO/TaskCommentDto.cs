namespace ProjectManagement.Blazor.DTO
{
    public class TaskCommentDto
    {
        public int Id { get; set; }
        public int TaskItemId { get; set; }

        public int UserId { get; set; }
        public string UserName { get; set; }

        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}