namespace Task_Management_API.Models
{
    public class Label
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public List<TaskItem> Tasks { get; set; } = [];
    }
}
