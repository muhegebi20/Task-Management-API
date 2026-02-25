using Task_Management_API.Models;

namespace Task_Management_API.Dtos.UserDTO
{
    public class UpdateUserDto
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
    }
}
