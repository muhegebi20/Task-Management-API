namespace Task_Management_API.Models
{
    public class ProjectMember
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;
        public Roles Role { get; set; } = Roles.Member;

        public DateOnly JoinedDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    }
}
