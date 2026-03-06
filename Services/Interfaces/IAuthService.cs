using Task_Management_API.Dtos.AuthDTO;
using Task_Management_API.Dtos.UserDTO;

namespace Task_Management_API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> Register(RegisterDto dto);
        Task<string> Login(LoginDto dto);
    }
}
