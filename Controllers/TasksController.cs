using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_Management_API.Data;
using Task_Management_API.Dtos.LabelDTO;
using Task_Management_API.Dtos.TaskDTO;
using Task_Management_API.Mapper;
using Task_Management_API.Models;

namespace Task_Management_API.Controllers
{
    [Route("api/tasks")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly TaskContext _context;
        public TasksController(TaskContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await _context.Tasks.Select(t=>t.ToTaskDto()).ToListAsync();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById([FromRoute] int id)
        {
            var task = await _context.Tasks.Include(u=>u.AssignedUser).Select(t=>t.ToTaskDto()).SingleOrDefaultAsync(t => t.Id == id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto task)
        {
            if (task == null) return BadRequest();
            var project = await _context.Projects.AnyAsync(p => p.Id == task.ProjectId);
            if(!project) return BadRequest("Once proje olusurunuz...");
            var assignedUser = await _context.Users.FirstOrDefaultAsync(u => task.AssignedUserId == u.Id);
            TaskItem taskItem = new()
            {
                Title = task.Title,
                Description = task.Description,
                ProjectId = task.ProjectId,
                AssignedUserId = task.AssignedUserId,
                Priority = task.Priority,
                Status = task.Status,
                DueDate = task.DueDate

            };
            taskItem.AssignedUser = assignedUser;
            var selectedLabels = await _context.Labels.Where(l => task.LabelIds.Contains(l.Id)).ToListAsync();
            taskItem.Labels.AddRange(selectedLabels);
            await _context.Tasks.AddAsync(taskItem);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTaskById), new { taskItem.Id}, taskItem.ToTaskDto());
        }

        [HttpPut("{taskId}")]
        public async Task<IActionResult> UpdateTask([FromBody] CreateTaskDto task, [FromRoute] int taskId)
        {
            var project = await _context.Projects.AnyAsync(p => p.Id == task.ProjectId);
            if (!project) return BadRequest("Once proje olusurunuz...");

            if (task == null) return BadRequest();
            var ExistingTask = await _context.Tasks.SingleOrDefaultAsync(t => t.Id == taskId);
            if (ExistingTask == null) return BadRequest();

            ExistingTask.Title = task.Title;
            ExistingTask.Description = task.Description;
            ExistingTask.Status = task.Status;
            ExistingTask.Priority = task.Priority;
            ExistingTask.DueDate = task.DueDate;
            ExistingTask.ProjectId = task.ProjectId;

            await _context.SaveChangesAsync();
            return Ok(ExistingTask.ToTaskDto());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask([FromRoute] int id)
        {
            var task = await _context.Tasks.SingleOrDefaultAsync(t => t.Id == id);
            if (task == null) return BadRequest();
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{taskId}/add-labels")]
        public async Task<IActionResult> AssignLabels([FromRoute] int taskId, [FromBody] AssignLabelsDto dto)
        {
            var taskItem = await _context.Tasks
                .Include(t => t.Labels)
                .SingleOrDefaultAsync(t => t.Id == taskId);

            if (taskItem == null) return NotFound("Görev bulunamadı.");

            var labels = await _context.Labels
                .Where(l => dto.LabelIds.Contains(l.Id))
                .ToListAsync();

            foreach (var label in labels)
            {
                if (!taskItem.Labels.Any(l => l.Id == label.Id))
                {
                    taskItem.Labels.Add(label);
                }
            }

            await _context.SaveChangesAsync();
            return Ok(taskItem.ToTaskDto());
        }

    }
}
