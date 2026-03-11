using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_Management_API.Data;
using Task_Management_API.Dtos.ProjectDTO;
using Task_Management_API.Mapper;
using Task_Management_API.Models;
using Task_Management_API.Services.Interfaces;

namespace Task_Management_API.Services
{
    public class ProjectService : IProjectService
    {
        private readonly TaskContext _context;
        private readonly ICurrentUserService _currentUserService;
        public ProjectService(TaskContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }
        public async Task<ProjectDto> CreateAsync(CreateProjectDto projectDto)
        {
            // buradaki statik Id'leri sonra degistirmeyi unutma
            if (projectDto == null) return null;
            if (!_currentUserService.IsAuthenticated) return null;

            var userId = _currentUserService.UserId;
            Project project = new()
            {
                Name = projectDto.Name,
                Description = projectDto.Description
            };
            
            ProjectMember member = new()
            {
                Project = project,
                Role = Roles.Admin,
                UserId = Convert.ToInt32(userId)
            };
            project.OwnerId = member.UserId;
            project.Members.Add(member);

            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
            return project.ToProjectDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id);
            if (project == null) return false;
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
    }

        // Plan (pseudocode):
        // 1. If current user is not authenticated -> return empty list.
        // 2. Try parse _currentUserService.UserId to int -> if fails return empty list.
        // 3. Query Projects including Members where either:
        //      - Project.OwnerId equals the parsed userId OR
        //      - Project.Members contains any member with UserId equals parsed userId.
        // 4. Project the results to ProjectDto using ToProjectDto() and return list.
        // 5. Keep query server-evaluated (use EF functions like Any) and avoid loading unrelated data.

        public async Task<List<ProjectDto>> GetAllAsync()
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return new List<ProjectDto>();
            }

            if (!int.TryParse(_currentUserService.UserId, out var userId))
            {
                return new List<ProjectDto>();
            }

            var projects = await _context.Projects
                .Include(p => p.Members)
                .Where(p => p.OwnerId == userId || p.Members.Any(m => m.UserId == userId))
                .Select(p => p.ToProjectDto())
                .ToListAsync();

            return projects;
        }

        public async Task<ProjectDto> GetByIdAsync(int id)
        {
            var project = await _context.Projects.SingleOrDefaultAsync(p => p.Id == id);
            return project?.ToProjectDto();
        }

        public async Task<ProjectDto> UpdateAsync(int id,   UpdateProjectDto projectDto)
        {
            if (projectDto == null) return null;
            var existingProject = await _context.Projects.SingleOrDefaultAsync(p => p.Id == id);
            if (existingProject == null) return null;

            existingProject.Name = projectDto.Name;
            existingProject.Description = projectDto.Description;
            await _context.SaveChangesAsync();
            return existingProject.ToProjectDto();
        }

        public async Task<bool> AddMember(int projectId, AddMemberDto member)
        {
            var project = await _context.Projects.Include(p => p.Members).FirstOrDefaultAsync(p => p.Id == projectId);
            var user = await _context.Users.AnyAsync(u => u.Id == member.UserId);

            if (!user) return false;
            if (project == null) return false;

            var isAlreadyMember = await _context.Members
                .AnyAsync(pm => pm.UserId == member.UserId && pm.ProjectId == projectId);
            if (isAlreadyMember) return false;
            ProjectMember newMember = new() { UserId = member.UserId, ProjectId = projectId, Role = member.Role };

            project.Members.Add(newMember);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
