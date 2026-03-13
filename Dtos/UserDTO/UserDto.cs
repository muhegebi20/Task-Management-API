using Task_Management_API.Models;

namespace Task_Management_API.Dtos.UserDTO
{
    public record UserDto(
        int Id,
        string Name,
        string Email,
        string Role,
        DateOnly CreatedDate
    );
}
