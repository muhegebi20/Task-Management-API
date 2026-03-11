namespace Task_Management_API.Services.Interfaces
{
    public interface ICurrentUserService
    {
        public string? UserId { get; }
        public string? Email { get; }
        public bool IsAuthenticated { get; }
    }
}
