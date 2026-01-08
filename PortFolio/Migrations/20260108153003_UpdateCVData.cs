using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PortFolio.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCVData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Testimonials",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.AddColumn<string>(
                name: "Technologies",
                table: "PortfolioItems",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Certifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Issuer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Year = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Certifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Educations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Degree = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Institution = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Period = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Educations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Certifications",
                columns: new[] { "Id", "Description", "DisplayOrder", "Issuer", "Title", "Year" },
                values: new object[,]
                {
                    { 1, ".NET Development Professional", 1, "Quad Trum Technologies", "2-year Experience Certificate", "2025" },
                    { 2, "3-month intensive training", 2, "Cloud Surge", "Microsoft Dynamics CRM Internship", "2024" },
                    { 3, "3 months web development training", 3, "Professional Training", "Web Technology Certificate", "2023" },
                    { 4, "3 months graphic design training", 4, "Design Institute", "Graphic Designer Certificate", "2022" }
                });

            migrationBuilder.InsertData(
                table: "Educations",
                columns: new[] { "Id", "Degree", "Description", "DisplayOrder", "Institution", "Period" },
                values: new object[] { 1, "Bachelor of Science in Computer Science", "Graduated with focus on software engineering and web technologies.", 1, "Arid Agriculture University", "Sep 2020 – April 2024" });

            migrationBuilder.UpdateData(
                table: "PortfolioItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "Description", "ImageUrl", "ProjectUrl", "Technologies", "Title" },
                values: new object[] { "Enterprise Application", "Cross-platform (web & desktop) app for equipment lifecycle tracking used by 50+ industrial clients. Automated work order generation and preventive maintenance scheduling, reducing downtime by 35%. Implemented real-time dashboards using Blazor interactive charts.", "/images/equipment-system.jpg", "#", "DevExpress XAF, .NET 8, Blazor, SQL Server", "XAF MaintMan – Equipment Maintenance System" });

            migrationBuilder.UpdateData(
                table: "PortfolioItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "Description", "ImageUrl", "ProjectUrl", "Technologies", "Title" },
                values: new object[] { "SaaS Application", "Multi-tenant Security management system with role-based access control (RBAC). Reduced API response time by 50% via caching and query optimization.", "/images/saas-app.jpg", "#", "ABP.IO, .NET Core, Angular, SQL Server", "ABP.IO BlueSkyTrail – Modular SaaS Web App" });

            migrationBuilder.InsertData(
                table: "PortfolioItems",
                columns: new[] { "Id", "Category", "Description", "DisplayOrder", "ImageUrl", "IsFeatured", "ProjectDate", "ProjectUrl", "Technologies", "Title" },
                values: new object[,]
                {
                    { 3, "Web Application", "Web application for online book management using repository pattern architecture with full CRUD operations.", 3, "/images/book-system.jpg", true, new DateTime(2023, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), "#", "ASP.NET Core MVC, EF Core, Web API, SQL, Bootstrap", "Online Book Management System" },
                    { 4, "Education Platform", "Learning Management System with JWT authentication, role-based access, and interactive course management.", 4, "/images/lms-system.jpg", true, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "#", "ASP.NET Web API, JWT, Angular, TypeScript, Bootstrap 5", "E-Education Platform (LMS)" },
                    { 5, "E-commerce", "Web-based online store application using Object-Oriented Programming concepts in C# and .NET Framework.", 5, "/images/shopping-platform.jpg", false, new DateTime(2022, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "#", "C#, .NET Framework, Windows Forms, SQL Server", "E-Shopping Platform" }
                });

            migrationBuilder.UpdateData(
                table: "Testimonials",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Feedback", "Name", "Position" },
                values: new object[] { "Ameer is a dedicated software engineer with strong .NET skills. His work on our enterprise applications significantly improved system efficiency.", "Shahrukh Bhatti", "CTO at Quadtrum Technologies" });

            migrationBuilder.UpdateData(
                table: "WorkExperiences",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Company", "Description", "Period", "Title" },
                values: new object[] { "Quadtrum Technologies", "Developed enterprise-grade applications using .NET Core, XAF and ABP.IO, improving system efficiency by 25%. Led a team to deliver cross-platform equipment management system, reducing manual reporting time by 40%. Integrated Azure DevOps for CI/CD pipelines.", "July 2024 – July 2025", "Software Developer" });

            migrationBuilder.UpdateData(
                table: "WorkExperiences",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Company", "CreatedDate", "Description", "Period", "Title" },
                values: new object[] { "Cloud Surge", new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Hands-on experience with Microsoft Dynamics 365 CRM customization, configuration and data management. Developed integrations and workflows connecting Dynamics 365 CRM with other systems using .NET and REST APIs.", "3 Months Internship", "Intern - Microsoft Dynamics 365" });

            migrationBuilder.UpdateData(
                table: "WorkExperiences",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Company", "CreatedDate", "Description", "Period", "Title" },
                values: new object[] { "TechVexa", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Built RESTful APIs with ASP.NET Core, enhancing third-party service integrations. Optimized SQL queries, reducing database response time by 30%.", "3 Months Internship", ".NET Development Intern" });

            migrationBuilder.InsertData(
                table: "WorkExperiences",
                columns: new[] { "Id", "Company", "CreatedDate", "Description", "DisplayOrder", "Period", "Title" },
                values: new object[] { 4, "11Values", new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Built different projects working with ASP.NET Core, enhancing third-party service integrations. Optimized SQL queries, reducing database response time by 30%.", 4, "2 Months Internship", ".NET Development Intern" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Certifications");

            migrationBuilder.DropTable(
                name: "Educations");

            migrationBuilder.DeleteData(
                table: "PortfolioItems",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PortfolioItems",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "PortfolioItems",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "WorkExperiences",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "Technologies",
                table: "PortfolioItems");

            migrationBuilder.UpdateData(
                table: "PortfolioItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "Description", "ImageUrl", "ProjectUrl", "Title" },
                values: new object[] { "Web Development", "Full-featured online store with payment integration", "/images/portfolio1.jpg", "https://example.com/project1", "E-commerce Website" });

            migrationBuilder.UpdateData(
                table: "PortfolioItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "Description", "ImageUrl", "ProjectUrl", "Title" },
                values: new object[] { "UI/UX Design", "Modern mobile application interface design", "/images/portfolio2.jpg", "https://example.com/project2", "Mobile App UI" });

            migrationBuilder.UpdateData(
                table: "Testimonials",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Feedback", "Name", "Position" },
                values: new object[] { "Excellent work! Delivered beyond expectations.", "John Doe", "CEO at TechCorp" });

            migrationBuilder.InsertData(
                table: "Testimonials",
                columns: new[] { "Id", "CreatedDate", "Feedback", "IsApproved", "Name", "Position", "Rating" },
                values: new object[] { 2, new DateTime(2024, 1, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Professional and highly skilled developer.", true, "Jenna Smith", "Marketing Director", 5 });

            migrationBuilder.UpdateData(
                table: "WorkExperiences",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Company", "Description", "Period", "Title" },
                values: new object[] { "Creative Agency", "Designed user interfaces for various web and mobile applications.", "2015-2018", "UI/UX Designer" });

            migrationBuilder.UpdateData(
                table: "WorkExperiences",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Company", "CreatedDate", "Description", "Period", "Title" },
                values: new object[] { "Tech Solutions Inc.", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Developed responsive web applications using ASP.NET Core.", "2018-2020", "Web Developer" });

            migrationBuilder.UpdateData(
                table: "WorkExperiences",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Company", "CreatedDate", "Description", "Period", "Title" },
                values: new object[] { "Innovate Digital", new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Building modern web applications with .NET 8 and React.", "2020-Present", "Full Stack Developer" });
        }
    }
}
