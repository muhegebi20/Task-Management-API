using Microsoft.AspNetCore.JsonPatch;
using Task_Management_API.Dtos.UserDTO;

namespace Task_Management_API.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetUsersAsync();
        Task<UserDto> GetUserByIdAsync(int userId);
        Task<UserDto> CreateUserAsync(CreateUserDto userDto);
        Task<UserDto> UpdateUserAsync(UpdateUserDto userDto, int userId);
        Task<bool> DeleteUserAsync(int userId);
        Task<UserDto> UpdateUserPartiallyAsync(int userId, JsonPatchDocument<UpdateUserDto> userDoc);
    }
}
