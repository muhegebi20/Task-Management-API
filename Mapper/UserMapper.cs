using Task_Management_API.Dtos;
using Task_Management_API.Models;

namespace Task_Management_API.Mapper
{
    public static class UserMapper
    {
        public static UserDto ToUserDto(this User user)
        {
            return new UserDto { Id = user.Id, Name = user.Name, Email = user.Email, Role = user.Role };
        }
    }
}
