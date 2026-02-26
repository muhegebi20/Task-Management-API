using Task_Management_API.Models;

namespace Task_Management_API.Dtos.TaskDTO
{
    public record ToTaskDto (
        int Id,
        string? Title, 
        string? Description,
        int ProjectId,
        string? AssignedUserName,
        TaskItemStatus Status,
        TaskPriority Priority,
        DateOnly? DueDate,
        DateOnly CreatedDate
      );
}
