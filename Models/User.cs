namespace Task_Management_API.Models
{
    public enum Roles
    {
        Member,
        Admin
    }
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public Roles Role { get; set; } = Roles.Member;
        public DateOnly CreatedDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public List<ProjectMember> ProjectMemberships { get; set; } = [];
        public List<TaskItem> AssignedTasks { get; set; } = [];
    }
}
