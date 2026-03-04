using Task_Management_API.Dtos.LabelDTO;
using Task_Management_API.Dtos.TaskDTO;

namespace Task_Management_API.Services.Interfaces
{
    public interface ITaskService
    {
        Task<List<ToTaskDto>> GetTasksAsync();
        Task<ToTaskDto> GetTaskById(int taskId);
        Task<ToTaskDto> UpdateTask(CreateTaskDto taskDto, int taskId);
        Task<bool> DeleteTaskAsync(int taskId);
        Task<ToTaskDto> AssignLabelsAsync(int taskId, AssignLabelsDto label);
        Task<ToTaskDto> CreateTaskAsync(CreateTaskDto taskDto);
    }
}
