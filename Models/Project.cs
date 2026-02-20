namespace Task_Management_API.Models
{
    /*
     * 📁 Project

Id

Name

Description

OwnerId (User)

CreatedDate
     */
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateOnly CreatedDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public List<User> Users { get; set; } = [];
        public List<TaskItem> Tasks { get; set; } = [];

    }
}
