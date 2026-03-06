using Task_Management_API.Models;

namespace Task_Management_API.Dtos.TaskDTO
{
    public record CreateTaskDto
    (
        string Title,
        string Description,
        int ProjectId,
        int? AssignedUserId,
        TaskItemStatus Status,
        TaskPriority Priority,
        DateOnly? DueDate,
        List<int>? LabelIds
    );
}
