using metier;

public class TaskItem
{
    public int Id { get; set; }
    public int ProjectId { get; set; }

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";

    public TaskState Status { get; set; } = TaskState.ToDo;

    public int Progress { get; set; }
    public Project? Project { get; set; }

    public int Order { get; set; }

    public int? AssignedUserId { get; set; }
    public User? AssignedUser { get; set; }

    public List<TaskComment> Comments { get; set; } = new();
   

}
