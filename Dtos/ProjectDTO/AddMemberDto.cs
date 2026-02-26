using Task_Management_API.Models;

namespace Task_Management_API.Dtos.ProjectDTO
{
    public record AddMemberDto
    {
        public int UserId { get; set; }
        public Roles Role { get; set; } = Roles.Member;
    }
}
