using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Task_Management_API.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ProjectId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "CreatedDate", "Description", "DueDate", "Priority", "ProjectId", "Status", "Title" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 2, 15), "Create wireframes and final UI design for the login page.", new DateOnly(2026, 3, 5), 2, 101, 1, "Design Login Page UI" },
                    { 2, new DateOnly(2026, 2, 16), "Develop backend API for user authentication and JWT generation.", new DateOnly(2026, 3, 10), 2, 101, 0, "Implement Authentication API" },
                    { 3, new DateOnly(2026, 2, 10), "Modify database schema to support new reporting features.", new DateOnly(2026, 2, 28), 1, 102, 2, "Database Schema Update" },
                    { 4, new DateOnly(2026, 2, 18), "Configure GitHub Actions for automated build and deployment.", new DateOnly(2026, 3, 12), 2, 103, 1, "Setup CI/CD Pipeline" },
                    { 5, new DateOnly(2026, 2, 20), "Add unit tests to cover business logic in service layer.", new DateOnly(2026, 3, 15), 1, 101, 0, "Write Unit Tests for Services" },
                    { 6, new DateOnly(2026, 2, 17), "Improve performance of slow-running SQL queries.", new DateOnly(2026, 3, 8), 2, 102, 1, "Optimize SQL Queries" },
                    { 7, new DateOnly(2026, 2, 19), "Prepare end-user documentation for the reporting module.", new DateOnly(2026, 3, 20), 0, 104, 0, "Create User Documentation" },
                    { 8, new DateOnly(2026, 2, 14), "Resolve transaction duplication issue in payment processing.", new DateOnly(2026, 2, 25), 3, 105, 1, "Fix Payment Gateway Bug" },
                    { 9, new DateOnly(2026, 2, 11), "Clean up and improve maintainability of notification service code.", new DateOnly(2026, 2, 27), 1, 103, 2, "Refactor Notification Service" },
                    { 10, new DateOnly(2026, 2, 20), "Perform internal security audit and fix identified vulnerabilities.", new DateOnly(2026, 3, 25), 2, 105, 0, "Conduct Security Audit" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tasks");
        }
    }
}
