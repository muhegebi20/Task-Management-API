using Task_Management_API.Dtos.ProjectDTO;

namespace Task_Management_API.Services.Interfaces
{
    public interface IProjectService
    {
        Task<List<ProjectDto>> GetAllAsync();
        Task<ProjectDto> GetByIdAsync(int id);
        Task<ProjectDto> CreateAsync(CreateProjectDto projectDto);
        Task<ProjectDto> UpdateAsync(int id, UpdateProjectDto projectDto);
        Task <bool> DeleteAsync(int id);
        Task<bool> AddMember(int projectId, AddMemberDto memberDto);
    }
}
