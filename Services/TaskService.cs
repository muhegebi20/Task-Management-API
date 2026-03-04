using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Task_Management_API.Data;
using Task_Management_API.Dtos.LabelDTO;
using Task_Management_API.Dtos.TaskDTO;
using Task_Management_API.Mapper;
using Task_Management_API.Models;
using Task_Management_API.Services.Interfaces;

namespace Task_Management_API.Services
{
    public class TaskService : ITaskService
    {
        private readonly TaskContext _context;
        public TaskService(TaskContext context)
        {
            _context = context;
        }
        public async Task<ToTaskDto> AssignLabelsAsync(int taskId, AssignLabelsDto labelsDto)
        {
            var taskItem = await _context.Tasks
                .Include(t => t.Labels)
                .SingleOrDefaultAsync(t => t.Id == taskId);

            if (taskItem == null) return null;

            var labels = await _context.Labels
                .Where(l => labelsDto.LabelIds.Contains(l.Id))
                .ToListAsync();

            foreach (var label in labels)
            {
                if (!taskItem.Labels.Any(l => l.Id == label.Id))
                {
                    taskItem.Labels.Add(label);
                }
            }

            await _context.SaveChangesAsync();
            return taskItem.ToTaskDto();
        }

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            var task = await _context.Tasks.SingleOrDefaultAsync(t => t.Id == taskId);
            if (task == null) return false;
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ToTaskDto> GetTaskById(int taskId)
        {
            var task = await _context.Tasks
                .Include(u => u.AssignedUser)
                .Select(t => t.ToTaskDto())
                .SingleOrDefaultAsync(t => t.Id == taskId);
            if (task == null) return null;
            return task;
        }

        public async Task<List<ToTaskDto>> GetTasksAsync()
        {
            var tasks = await _context.Tasks.Select(t => t.ToTaskDto()).ToListAsync();
            return tasks;
        }

        public async Task<ToTaskDto> UpdateTask(CreateTaskDto taskDto, int taskId)
        {
            var project = await _context.Projects.AnyAsync(p => p.Id == taskDto.ProjectId);
            if (!project) return null;

            if (taskDto == null) return null;
            var ExistingTask = await _context.Tasks.SingleOrDefaultAsync(t => t.Id == taskId);
            if (ExistingTask == null) return null;

            ExistingTask.Title = taskDto.Title;
            ExistingTask.Description = taskDto.Description;
            ExistingTask.Status = taskDto.Status;
            ExistingTask.Priority = taskDto.Priority;
            ExistingTask.DueDate = taskDto.DueDate;
            ExistingTask.ProjectId = taskDto.ProjectId;

            await _context.SaveChangesAsync();
            return ExistingTask.ToTaskDto();
        }

        public async Task<ToTaskDto> CreateTaskAsync(CreateTaskDto taskDto)
        {
            if (taskDto == null) return null;
            var project = await _context.Projects.AnyAsync(p => p.Id == taskDto.ProjectId);
            if (!project) return null;
            var assignedUser = await _context.Users.FirstOrDefaultAsync(u => taskDto.AssignedUserId == u.Id);
            TaskItem taskItem = new()
            {
                Title = taskDto.Title,
                Description = taskDto.Description,
                ProjectId = taskDto.ProjectId,
                AssignedUserId = taskDto.AssignedUserId,
                Priority = taskDto.Priority,
                Status = taskDto.Status,
                DueDate = taskDto.DueDate

            };
            taskItem.AssignedUser = assignedUser;
            var selectedLabels = await _context.Labels.Where(l => taskDto.LabelIds.Contains(l.Id)).ToListAsync();
            taskItem.Labels.AddRange(selectedLabels);
            await _context.Tasks.AddAsync(taskItem);
            await _context.SaveChangesAsync();
            return taskItem.ToTaskDto();
        }
    }
}
