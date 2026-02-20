using Microsoft.EntityFrameworkCore;
using Task_Management_API.Models;

namespace Task_Management_API.Data
{
    public class TaskContext : DbContext
    {
        public TaskContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet<TaskItem> Tasks { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    Id = 1,
                    Title = "Design Login Page UI",
                    Description = "Create wireframes and final UI design for the login page.",
                    Status = TaskItemStatus.InProgress,
                    Priority = TaskPriority.High,
                    DueDate = new DateOnly(2026, 3, 5),
                    ProjectId = 101,
                    CreatedDate = new DateOnly(2026, 2, 15)
                },

new TaskItem
{
    Id = 2,
    Title = "Implement Authentication API",
    Description = "Develop backend API for user authentication and JWT generation.",
    Status = TaskItemStatus.NotStarted,
    Priority = TaskPriority.High,
    DueDate = new DateOnly(2026, 3, 10),
    ProjectId = 101,
    CreatedDate = new DateOnly(2026, 2, 16)
},

new TaskItem
{
    Id = 3,
    Title = "Database Schema Update",
    Description = "Modify database schema to support new reporting features.",
    Status = TaskItemStatus.Completed,
    Priority = TaskPriority.Medium,
    DueDate = new DateOnly(2026, 2, 28),
    ProjectId = 102,
    CreatedDate = new DateOnly(2026, 2, 10)
},

new TaskItem
{
    Id = 4,
    Title = "Setup CI/CD Pipeline",
    Description = "Configure GitHub Actions for automated build and deployment.",
    Status = TaskItemStatus.InProgress,
    Priority = TaskPriority.High,
    DueDate = new DateOnly(2026, 3, 12),
    ProjectId = 103,
    CreatedDate = new DateOnly(2026, 2, 18)
},

new TaskItem
{
    Id = 5,
    Title = "Write Unit Tests for Services",
    Description = "Add unit tests to cover business logic in service layer.",
    Status = TaskItemStatus.NotStarted,
    Priority = TaskPriority.Medium,
    DueDate = new DateOnly(2026, 3, 15),
    ProjectId = 101,
    CreatedDate = new DateOnly(2026, 2, 20)
},

new TaskItem
{
    Id = 6,
    Title = "Optimize SQL Queries",
    Description = "Improve performance of slow-running SQL queries.",
    Status = TaskItemStatus.InProgress,
    Priority = TaskPriority.High,
    DueDate = new DateOnly(2026, 3, 8),
    ProjectId = 102,
    CreatedDate = new DateOnly(2026, 2, 17)
},

new TaskItem
{
    Id = 7,
    Title = "Create User Documentation",
    Description = "Prepare end-user documentation for the reporting module.",
    Status = TaskItemStatus.NotStarted,
    Priority = TaskPriority.Low,
    DueDate = new DateOnly(2026, 3, 20),
    ProjectId = 104,
    CreatedDate = new DateOnly(2026, 2, 19)
},

new TaskItem
{
    Id = 8,
    Title = "Fix Payment Gateway Bug",
    Description = "Resolve transaction duplication issue in payment processing.",
    Status = TaskItemStatus.InProgress,
    Priority = TaskPriority.Critical,
    DueDate = new DateOnly(2026, 2, 25),
    ProjectId = 105,
    CreatedDate = new DateOnly(2026, 2, 14)
},

new TaskItem
{
    Id = 9,
    Title = "Refactor Notification Service",
    Description = "Clean up and improve maintainability of notification service code.",
    Status = TaskItemStatus.Completed,
    Priority = TaskPriority.Medium,
    DueDate = new DateOnly(2026, 2, 27),
    ProjectId = 103,
    CreatedDate = new DateOnly(2026, 2, 11)
},

new TaskItem
{
    Id = 10,
    Title = "Conduct Security Audit",
    Description = "Perform internal security audit and fix identified vulnerabilities.",
    Status = TaskItemStatus.NotStarted,
    Priority = TaskPriority.High,
    DueDate = new DateOnly(2026, 3, 25),
    ProjectId = 105,
    CreatedDate = new DateOnly(2026, 2, 20)
}
                );
        }
    }

}
