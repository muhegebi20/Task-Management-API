using Microsoft.EntityFrameworkCore;
using System;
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
        private readonly ICurrentUserService _currentUserService;
        public TaskService(TaskContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }
        public async Task<ToTaskDto> AssignLabelsAsync(int projectId, int taskId, AssignLabelsDto labelsDto)
        {
            var taskItem = await _context.Tasks.Where(t => t.ProjectId == projectId)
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

        public async Task<bool> DeleteTaskAsync(int projectId, int taskId)
        {
            var currentUserId = Convert.ToInt32(_currentUserService.UserId);
            var project = await _context.Projects.AnyAsync(p => p.OwnerId == currentUserId && p.Id == projectId);
            if (!project) throw new Exception("Bu isleme yapamazsiniz.");
            var task = await _context.Tasks.Where(t => t.ProjectId == projectId).SingleOrDefaultAsync(t => t.Id == taskId);
            if (task == null) throw new Exception("Boyle bir task bulunamiyor!");
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ToTaskDto> GetTaskById(int projectId, int taskId)
        {
            var task = await _context.Tasks
                .Where(t=>t.ProjectId==projectId)
                .Include(u => u.AssignedUser)
                .SingleOrDefaultAsync(t => t.Id == taskId);
            if (task == null) throw new Exception("Task bulunamadi!");
            return task.ToTaskDto();
        }

        public async Task<List<ToTaskDto>> GetTasksAsync(int projectId)
        {
            var tasks = await _context.Tasks
                .Where(t => t.ProjectId == projectId)
                .Include(u=>u.AssignedUser)
                .Select(t => t.ToTaskDto())
                .ToListAsync();
            return tasks;
        }

        public async Task<ToTaskDto> UpdateTask(int projectId, CreateTaskDto taskDto, int taskId)
        {
            var project = await _context.Projects.AnyAsync(p => p.Id == projectId);
            if (!project) throw new Exception("Proje bulunamadi!");

            if (taskDto == null) throw new Exception("Bos alanlari doldurunuz!");
            var ExistingTask = await _context.Tasks.Where(t => t.ProjectId == projectId).SingleOrDefaultAsync(t => t.Id == taskId);
            if (ExistingTask != null) throw new Exception("Bos task zaten var!");

            ExistingTask.Title = taskDto.Title;
            ExistingTask.Description = taskDto.Description;
            ExistingTask.Status = taskDto.Status;
            ExistingTask.Priority = taskDto.Priority;
            ExistingTask.DueDate = taskDto.DueDate;
            ExistingTask.ProjectId = projectId;

            await _context.SaveChangesAsync();
            return ExistingTask.ToTaskDto();
        }
        public async Task<ToTaskDto> CreateTaskAsync(int projectId, CreateTaskDto taskDto)
        {
            if (taskDto == null) throw new Exception("Bos alanlari doldurunuz!");
            var project = await _context.Projects.AnyAsync(p => p.Id == projectId);
            if (!project) throw new Exception("Proje bulunamadi!");

            var currentUserId = Convert.ToInt32(_currentUserService.UserId);
            var isMember = await _context.Members.AnyAsync(m => m.UserId == currentUserId && m.ProjectId == projectId);
            var isOwner = await _context.Projects.AnyAsync(p=>p.OwnerId == currentUserId && p.Id == projectId);
            if (!isMember && !isOwner && !string.Equals(_currentUserService.Role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("Bu islem yapma yetkiniz yok!");
            }

            var assignedUser = await _context.Users.FirstOrDefaultAsync(u => taskDto.AssignedUserId == u.Id);
            TaskItem taskItem = new()
            {
                Title = taskDto.Title,
                Description = taskDto.Description,
                ProjectId = projectId,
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
