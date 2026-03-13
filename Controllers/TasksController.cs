using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Task_Management_API.Data;
using Task_Management_API.Dtos.LabelDTO;
using Task_Management_API.Dtos.TaskDTO;
using Task_Management_API.Mapper;
using Task_Management_API.Models;
using Task_Management_API.Services.Interfaces;

namespace Task_Management_API.Controllers
{
    [Route("api/projects/{projectId}/tasks")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskServices;
        public TasksController(ITaskService taskInterface)
        {
            _taskServices = taskInterface;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllTasks([FromRoute] int projectId)
        {
            var tasks = await _taskServices.GetTasksAsync(projectId);
            return Ok(tasks);
        }

        [HttpGet("{taskId}")]
        [Authorize]
        public async Task<IActionResult> GetTaskById([FromRoute] int projectId, [FromRoute] int taskId)
        {
            var task = await _taskServices.GetTaskById(projectId, taskId);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateTask([FromRoute] int projectId, [FromBody] CreateTaskDto dto)
        {
            if (dto == null) return BadRequest();
            var task = await _taskServices.CreateTaskAsync(projectId, dto);
            if(task == null) return BadRequest("Lutfen proje olusurunuz...");
            return Ok(task);
        }

        [HttpPut("{taskId}")]
        [Authorize]
        public async Task<IActionResult> UpdateTask([FromRoute] int projectId, [FromBody] CreateTaskDto task, [FromRoute] int taskId)
        {
            if (task == null) return BadRequest();
            var project = await _taskServices.UpdateTask(projectId, task, taskId);
            if (project == null) return BadRequest("proje Guncellenemedi...");
            return Ok(project);
        }

        [HttpDelete("{taskId}")]
        [Authorize]
        public async Task<IActionResult> DeleteTask([FromRoute] int projectId, [FromRoute] int taskId)
        {
            var taskDeleted = await _taskServices.DeleteTaskAsync(projectId, taskId);
            if (!taskDeleted) return BadRequest("Kayit Silinemedi...");
            return NoContent();
        }

        [HttpPost("{taskId}/add-labels")]
        [Authorize]
        public async Task<IActionResult> AssignLabels([FromRoute] int projectId, [FromRoute] int taskId, [FromBody] AssignLabelsDto dto)
        {
            var taskItem = await _taskServices.AssignLabelsAsync(projectId, taskId, dto);
            if (taskItem == null) return NotFound("Görev bulunamadı.");
            return Ok(taskItem);
        }

    }
}
