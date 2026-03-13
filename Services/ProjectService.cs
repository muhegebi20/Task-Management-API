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
            if (projectDto == null) throw new Exception("Lutfen bos alanlari doldurunuz!");
            if (!_currentUserService.IsAuthenticated) throw new Exception("Once giris yapiniz!");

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
            if (project == null) throw new Exception("Bu proje bulunamadi!");
            var currentUserId = Convert.ToInt32( _currentUserService.UserId);
            var isAdmin = _currentUserService.Role == "Admin";
            if(project.OwnerId != currentUserId && !isAdmin)
            {
                throw new Exception("Bu projeyi silmek için yetkiniz yok!");
            } 

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
    }

        public async Task<List<ProjectDto>> GetAllAsync()
        {
            var isAdmin = _currentUserService.Role == "Admin";
            IQueryable<Project> query = _context.Projects;
            var userId = Convert.ToInt32(_currentUserService.UserId);
            if (!isAdmin)
            {
                query = query.Where(p => p.OwnerId == userId || p.Members.Any(m => m.UserId == userId));
            }

            return await query.Select(p=>p.ToProjectDto()).ToListAsync();
        }

        public async Task<ProjectDto> GetByIdAsync(int id)
        {
            var project = await _context.Projects.SingleOrDefaultAsync(p => p.Id == id);
            return project?.ToProjectDto();
        }

        public async Task<ProjectDto> UpdateAsync(int id,   UpdateProjectDto projectDto)
        {
            if (projectDto == null) throw new Exception("Bos alanlari doldurunuz!"); ;
            var existingProject = await _context.Projects.SingleOrDefaultAsync(p => p.Id == id);
            if (existingProject == null) throw new Exception("Bu proje bulunamadi!");
            var isAdmin = _currentUserService.Role == "Admin";
            if(existingProject.OwnerId.ToString() != _currentUserService.UserId && !isAdmin)
            {
                throw new Exception("Bu projeyi guncelleme yetkiniz yok");
            }
            existingProject.Name = projectDto.Name;
            existingProject.Description = projectDto.Description;
            await _context.SaveChangesAsync();
            return existingProject.ToProjectDto();
        }

        public async Task<bool> AddMember(int projectId, AddMemberDto member)
        {
            var project = await _context.Projects.Include(p => p.Members).FirstOrDefaultAsync(p => p.Id == projectId);
            var user = await _context.Users.AnyAsync(u => u.Id == member.UserId);

            if (!user) throw new Exception("Bu kullanici bulunamadi!");
            if (project == null) throw new Exception("Bu proje bulunmuyor!");
            var isAlreadyMember = await _context.Members
                .AnyAsync(pm => pm.UserId == member.UserId && pm.ProjectId == projectId);
            if (isAlreadyMember) return false;
            ProjectMember newMember = new() { UserId = member.UserId, ProjectId = projectId, Role = member.Role };
            var currentUserId = Convert.ToInt32(_currentUserService.UserId);
            if (_currentUserService.Role != "Admin" && currentUserId != project.OwnerId)
            {
                throw new Exception("Bu islem icin yetkiniz yok");
            }
            project.Members.Add(newMember);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
