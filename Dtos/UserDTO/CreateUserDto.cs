using Task_Management_API.Models;

namespace Task_Management_API.Dtos.UserDTO
{
    public record CreateUserDto(
    string Name,
    string Email,
    string Password
);
}
