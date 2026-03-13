using System.Security.Claims;
using Task_Management_API.Models;
using Task_Management_API.Services.Interfaces;
namespace Task_Management_API.Services
{
    public class CurrentUserService: ICurrentUserService
    {
        private readonly IHttpContextAccessor _contextAccessor;
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _contextAccessor = httpContextAccessor;
        }

        public string? UserId => _contextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        public string? Email => _contextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Email);
        public string? Role => _contextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Role);
        public bool IsAuthenticated => _contextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
    }
}
