using Task_Management_API.Dtos.LabelDTO;
using Task_Management_API.Dtos.TaskDTO;

namespace Task_Management_API.Services.Interfaces
{
    public interface ITaskService
    {
        Task<List<ToTaskDto>> GetTasksAsync(int projectId);
        Task<ToTaskDto> GetTaskById(int projectId, int taskId);
        Task<ToTaskDto> UpdateTask(int projectId, CreateTaskDto taskDto, int taskId);
        Task<bool> DeleteTaskAsync(int projectId, int taskId);
        Task<ToTaskDto> AssignLabelsAsync(int projectId, int taskId, AssignLabelsDto label);
        Task<ToTaskDto> CreateTaskAsync(int projectId, CreateTaskDto taskDto);
    }
}
