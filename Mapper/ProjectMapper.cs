using Task_Management_API.Dtos.ProjectDTO;
using Task_Management_API.Models;

namespace Task_Management_API.Mapper
{
    public static class ProjectMapper
    {
        public static ProjectDto ToProjectDto(this Project project)
        {
            return new ProjectDto(
                project.Id,
                project.Name,
                project.Description,
                project.CreatedDate);
        }
    }
}
