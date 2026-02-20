using System.ComponentModel.DataAnnotations;

namespace Task_Management_API.Models
{
    public enum TaskItemStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Cancelled
    }

    public enum TaskPriority
    {
        Low,
        Medium,
        High,
        Critical
    }
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        public TaskItemStatus Status { get; set; } = TaskItemStatus.NotStarted;

        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        public DateOnly? DueDate { get; set; }


        public DateOnly CreatedDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public int ProjectId { get; set; }

        public Project Project {  set; get; }

    }

}
