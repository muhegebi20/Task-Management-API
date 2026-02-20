using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task_Management_API.Data;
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
        public IActionResult GetAllTasks()
        {
            // DbSet.Find(...) expects a primary key value. Calling Find() with no arguments
            // will not retrieve all rows. Use ToList() to load all tasks from the database.
            var tasks = _context.Tasks.ToList();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public IActionResult GetTaskById([FromRoute] int id)
        {
            var task = _context.Tasks.SingleOrDefault(t => t.Id == id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public IActionResult CreateTask([FromBody] TaskItem task)
        {
            if (task == null) return BadRequest();
            _context.Tasks.Add(task);
            _context.SaveChanges();
            return StatusCode(200, task);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTask([FromBody] TaskItem task, [FromRoute] int id)
        {
            var ExistingTask = _context.Tasks.SingleOrDefault(t=>t.Id==id);
            if (ExistingTask == null) return BadRequest();
            ExistingTask.Id = id;
            ExistingTask.Title = task.Title;
            ExistingTask.Description = task.Description;
            ExistingTask.Status = task.Status;
            ExistingTask.Priority = task.Priority;
            ExistingTask.DueDate = task.DueDate;
            ExistingTask.ProjectId = task.ProjectId;

            _context.SaveChanges();
            return Ok(ExistingTask);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTask([FromRoute] int id)
        {
            var task = _context.Tasks.SingleOrDefault(t => t.Id == id);
            if (task == null) return BadRequest();
            _context.Tasks.Remove(task);
            _context.SaveChanges();
            return NoContent();
        }

    }
}
