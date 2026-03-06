using Task_Management_API.Dtos.TaskDTO;
using Task_Management_API.Models;

namespace Task_Management_API.Mapper
{
    public static class TaskItemMapper
    {
        public static ToTaskDto ToTaskDto(this TaskItem taskItem)
        {
            return new ToTaskDto(
                taskItem.Id,
                taskItem.Title,
                taskItem.Description,
                taskItem.ProjectId,
                taskItem.AssignedUser?.Name,
                taskItem.Status.ToString(),
                taskItem.Priority.ToString(),
                taskItem.DueDate,
                taskItem.CreatedDate);
        }
    }
}
