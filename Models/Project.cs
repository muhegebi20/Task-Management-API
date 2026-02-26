namespace Task_Management_API.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int OwnerId { get; set; }
        public DateOnly CreatedDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public List<ProjectMember> Members { get; set; } = [];
        public List<TaskItem> Tasks { get; set; } = [];

    }
}
