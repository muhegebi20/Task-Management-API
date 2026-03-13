namespace Task_Management_API.Services.Interfaces
{
    public interface ICurrentUserService
    {
        public string? UserId { get; }
        public string? Email { get; }
        public string? Role { get; }
        public bool IsAuthenticated { get; }
    }
}
