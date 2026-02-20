using Task_Management_API.Models;

namespace Task_Management_API.Dtos
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Roles Role { get; set; } = Roles.Member;
    }
}
