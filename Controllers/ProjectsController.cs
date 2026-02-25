using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task_Management_API.Data;
using Task_Management_API.Models;

namespace Task_Management_API.Controllers
{
    [Route("api/projects")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly TaskContext _context;
        public ProjectsController(TaskContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetProjects()
        {
            var projects = _context.Projects.ToList();
            return StatusCode(200, projects);
        }

        [HttpGet("{id}")]
        public IActionResult GetOneProject(int id)
        {
            var project = _context.Projects.SingleOrDefault(p => p.Id == id);
            if (project == null) return NotFound(new { StatusCode = 404, message = $"Project with Id = {id} not found!" });
            return Ok(project);
        }
        [HttpPost]
        public IActionResult CreateProject([FromBody] Project project)
        {
            if(project == null) return BadRequest();
            _context.Projects.Add(project);
            _context.SaveChanges();
            return Ok(project);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProject([FromRoute] int id, [FromBody] Project project)
        {
            if(project == null) return BadRequest();
            var existingProject = _context.Projects.SingleOrDefault(project => project.Id == id);
            if (existingProject == null) return NotFound(new { StatusCode = 404, message = $"this project doesn't exist" });

            existingProject.Name = project.Name;
            existingProject.Description = project.Description;
            _context.SaveChanges();
            return Ok(existingProject);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProject([FromRoute] int id)
        {
            var project = _context.Projects.FirstOrDefault(p => p.Id == id);
            if (project == null) return NotFound( new { StatusCode = 404, message = $"Project with Id = {id} not found!" });
            _context.Projects.Remove(project);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
