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
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskItemStatus Status { get; set; } = TaskItemStatus.NotStarted;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public DateOnly? DueDate { get; set; }
        public DateOnly CreatedDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

        // Bir Task'ın bir sahibi (User) olmalı
        public int? AssignedUserId { get; set; }
        public User? AssignedUser { get; set; }

        // Project İlişkisi (1-N)
        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        // Label İlişkisi (N-N)
        public List<Label> Labels { get; set; } = [];

        public List<Comment> Comments { get; set; } = [];
    }

}
