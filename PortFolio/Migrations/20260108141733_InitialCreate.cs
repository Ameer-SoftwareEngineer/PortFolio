using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PortFolio.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PortfolioItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProjectUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProjectDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortfolioItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Testimonials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Feedback = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Testimonials", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkExperiences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Company = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Period = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkExperiences", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "PortfolioItems",
                columns: new[] { "Id", "Category", "Description", "DisplayOrder", "ImageUrl", "IsFeatured", "ProjectDate", "ProjectUrl", "Title" },
                values: new object[,]
                {
                    { 1, "Web Development", "Full-featured online store with payment integration", 1, "/images/portfolio1.jpg", true, new DateTime(2023, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "https://example.com/project1", "E-commerce Website" },
                    { 2, "UI/UX Design", "Modern mobile application interface design", 2, "/images/portfolio2.jpg", true, new DateTime(2023, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "https://example.com/project2", "Mobile App UI" }
                });

            migrationBuilder.InsertData(
                table: "Testimonials",
                columns: new[] { "Id", "CreatedDate", "Feedback", "IsApproved", "Name", "Position", "Rating" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Excellent work! Delivered beyond expectations.", true, "John Doe", "CEO at TechCorp", 5 },
                    { 2, new DateTime(2024, 1, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Professional and highly skilled developer.", true, "Jenna Smith", "Marketing Director", 5 }
                });

            migrationBuilder.InsertData(
                table: "WorkExperiences",
                columns: new[] { "Id", "Company", "CreatedDate", "Description", "DisplayOrder", "Period", "Title" },
                values: new object[,]
                {
                    { 1, "Creative Agency", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Designed user interfaces for various web and mobile applications.", 1, "2015-2018", "UI/UX Designer" },
                    { 2, "Tech Solutions Inc.", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Developed responsive web applications using ASP.NET Core.", 2, "2018-2020", "Web Developer" },
                    { 3, "Innovate Digital", new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Building modern web applications with .NET 8 and React.", 3, "2020-Present", "Full Stack Developer" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PortfolioItems");

            migrationBuilder.DropTable(
                name: "Testimonials");

            migrationBuilder.DropTable(
                name: "WorkExperiences");
        }
    }
}
