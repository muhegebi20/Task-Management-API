using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task_Management_API.Data;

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
    }
}
