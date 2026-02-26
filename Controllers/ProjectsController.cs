using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_Management_API.Data;
using Task_Management_API.Dtos.ProjectDTO;
using Task_Management_API.Mapper;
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
        public async Task< IActionResult> GetProjects()
        {
            var projects = await _context.Projects.Select(p=>p.ToProjectDto()).ToListAsync();
            return StatusCode(200, projects);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOneProject(int id)
        {
            var project = await _context.Projects.SingleOrDefaultAsync(p => p.Id == id);
            if (project == null) return NotFound(new { StatusCode = 404, message = $"Project with Id = {id} not found!" });
            return StatusCode(200, project.ToProjectDto());
        }
        
        

        
        [HttpPost]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectDto newProject)
        {
            // buradaki statik Id'leri sonra degistirmeyi unutma

            if(newProject == null) return BadRequest();
            var existsUser = await _context.Users.AnyAsync(u => u.Id == 1);
            if (!existsUser) return BadRequest(new {StatusCode=403, message="Lutfen giris yapiniz."});

            Project project = new() 
            { 
                Name = newProject.Name, 
                Description = newProject.Description 
            };

            ProjectMember member = new() 
            { 
                Project = project, 
                Role=Roles.Admin, 
                UserId=1 
            };
            project.OwnerId = member.UserId;
            project.Members.Add(member);

            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOneProject), new { project.Id }, project.ToProjectDto());
        }






        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject([FromRoute] int id, [FromBody] UpdateProjectDto project)
        {
            if(project == null) return BadRequest();
            var existingProject = await _context.Projects.SingleOrDefaultAsync(p => p.Id == id);
            if (existingProject == null) return NotFound(new { StatusCode = 404, message = $"this project doesn't exist" });

            existingProject.Name = project.Name;
            existingProject.Description = project.Description;
            await _context.SaveChangesAsync();
            return StatusCode(200, existingProject.ToProjectDto());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject([FromRoute] int id)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id);
            if (project == null) return NotFound( new { StatusCode = 404, message = $"Project with Id = {id} not found!" });
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{projectId}/add-member")]
        public async Task<IActionResult> AddMember([FromRoute] int projectId, [FromBody] AddMemberDto member)
        {
            var project = await _context.Projects.Include(p=>p.Members).FirstOrDefaultAsync(p => p.Id == projectId);
            var user = await _context.Users.AnyAsync(u => u.Id == member.UserId);

            if (!user) return BadRequest("Bu Kullanici kayitli degil.");
            if(project == null) return BadRequest("Project doesn't exist");

            var isAlreadyMember = await _context.Members
                .AnyAsync(pm => pm.UserId == member.UserId && pm.ProjectId == projectId);
            if (isAlreadyMember) return BadRequest("Bu kullanıcı zaten bu projenin üyesi.");
            ProjectMember newMember = new() { UserId = member.UserId, ProjectId= projectId, Role=member.Role };
            
            project.Members.Add(newMember);
            await _context.SaveChangesAsync();
            return Created();
        }
    }
}
