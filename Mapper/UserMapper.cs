using Task_Management_API.Dtos.UserDTO;
using Task_Management_API.Models;

namespace Task_Management_API.Mapper
{
    public static class UserMapper
    {
        public static UserDto ToUserDto(this User user)
        {
            return new UserDto(
                user.Id,
                user.Name,
                user.Email,
                user.Role.ToString(),
                user.CreatedDate
            );
        }
    }
}
