using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_Management_API.Data;
using Task_Management_API.Dtos.ProjectDTO;
using Task_Management_API.Mapper;
using Task_Management_API.Models;
using Task_Management_API.Services;
using Task_Management_API.Services.Interfaces;

namespace Task_Management_API.Controllers
{
    [Route("api/projects")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        [Authorize]
        public async Task< IActionResult> GetProjects()
        {
            var projects = await _projectService.GetAllAsync();

            return StatusCode(200, projects);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetOneProject(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project == null) return NotFound(new { StatusCode = 404, message = $"Project with Id = {id} not found!" });
            return Ok(project);
        }
        
        [HttpPost]
        [Authorize(Roles="Admin")]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectDto newProject)
        {
            var project = await _projectService.CreateAsync(newProject);
            if (project == null) return BadRequest("Kullanıcı bulunamadı veya veri hatalı.");
            return CreatedAtAction(nameof(GetOneProject), new { project.Id }, project);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateProject([FromRoute] int id, [FromBody] UpdateProjectDto project)
        {
            if(project == null) return BadRequest("veri hatalı.");
            var existingProject = await _projectService.UpdateAsync(id, project);
            if (existingProject == null) return BadRequest("Kullanıcı bulunamadı veya veri hatalı.");
            return Ok(existingProject);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteProject([FromRoute] int id)
        {
            var projectDeleted = await _projectService.DeleteAsync(id);
            if (!projectDeleted) return NotFound( new { StatusCode = 404, message = $"Project with Id = {id} not found!" });
            return NoContent();
        }

        [HttpPost("{projectId}/add-member")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddMember([FromRoute] int projectId, [FromBody] AddMemberDto member)
        {
            var project = await _projectService.AddMember(projectId, member);
            if (!project) return BadRequest("Bir hata olustu.");
            return Created();
        }
    }
}
