using Microsoft.EntityFrameworkCore;
using PortFolio.Models;

namespace PortFolio.Data.Db
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {
        }

        public DbSet<WorkExperience> WorkExperiences { get; set; }
        public DbSet<ClientTestimonial> Testimonials { get; set; }
        public DbSet<PortfolioItem> PortfolioItems { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<Certification> Certifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var fixedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Work Experience Seed Data from your CV
            modelBuilder.Entity<WorkExperience>().HasData(
                new WorkExperience
                {
                    Id = 1,
                    Title = "Software Developer",
                    Company = "Quadtrum Technologies",
                    Period = "July 2024 – July 2025",
                    Description = "Developed enterprise-grade applications using .NET Core, XAF and ABP.IO, improving system efficiency by 25%. Led a team to deliver cross-platform equipment management system, reducing manual reporting time by 40%. Integrated Azure DevOps for CI/CD pipelines.",
                    DisplayOrder = 1,
                    CreatedDate = fixedDate
                },
                new WorkExperience
                {
                    Id = 2,
                    Title = "Intern - Microsoft Dynamics 365",
                    Company = "Cloud Surge",
                    Period = "3 Months Internship",
                    Description = "Hands-on experience with Microsoft Dynamics 365 CRM customization, configuration and data management. Developed integrations and workflows connecting Dynamics 365 CRM with other systems using .NET and REST APIs.",
                    DisplayOrder = 2,
                    CreatedDate = fixedDate.AddDays(1)
                },
                new WorkExperience
                {
                    Id = 3,
                    Title = ".NET Development Intern",
                    Company = "TechVexa",
                    Period = "3 Months Internship",
                    Description = "Built RESTful APIs with ASP.NET Core, enhancing third-party service integrations. Optimized SQL queries, reducing database response time by 30%.",
                    DisplayOrder = 3,
                    CreatedDate = fixedDate.AddDays(2)
                },
                new WorkExperience
                {
                    Id = 4,
                    Title = ".NET Development Intern",
                    Company = "11Values",
                    Period = "2 Months Internship",
                    Description = "Built different projects working with ASP.NET Core, enhancing third-party service integrations. Optimized SQL queries, reducing database response time by 30%.",
                    DisplayOrder = 4,
                    CreatedDate = fixedDate.AddDays(3)
                }
            );

            // Testimonials from your references
            modelBuilder.Entity<ClientTestimonial>().HasData(
                new ClientTestimonial
                {
                    Id = 1,
                    Name = "Shahrukh Bhatti",
                    Feedback = "Ameer is a dedicated software engineer with strong .NET skills. His work on our enterprise applications significantly improved system efficiency.",
                    Position = "CTO at Quadtrum Technologies",
                    Rating = 5,
                    IsApproved = true,
                    CreatedDate = fixedDate.AddDays(4)
                }
            );

            // Portfolio Projects from your CV
            modelBuilder.Entity<PortfolioItem>().HasData(
                new PortfolioItem
                {
                    Id = 1,
                    Title = "XAF MaintMan – Equipment Maintenance System",
                    Description = "Cross-platform (web & desktop) app for equipment lifecycle tracking used by 50+ industrial clients. Automated work order generation and preventive maintenance scheduling, reducing downtime by 35%. Implemented real-time dashboards using Blazor interactive charts.",
                    Category = "Enterprise Application",
                    ImageUrl = "/images/equipment-system.jpg",
                    ProjectUrl = "#",
                    DisplayOrder = 1,
                    IsFeatured = true,
                    ProjectDate = fixedDate.AddMonths(-3),
                    Technologies = "DevExpress XAF, .NET 8, Blazor, SQL Server"
                },
                new PortfolioItem
                {
                    Id = 2,
                    Title = "ABP.IO BlueSkyTrail – Modular SaaS Web App",
                    Description = "Multi-tenant Security management system with role-based access control (RBAC). Reduced API response time by 50% via caching and query optimization.",
                    Category = "SaaS Application",
                    ImageUrl = "/images/saas-app.jpg",
                    ProjectUrl = "#",
                    DisplayOrder = 2,
                    IsFeatured = true,
                    ProjectDate = fixedDate.AddMonths(-6),
                    Technologies = "ABP.IO, .NET Core, Angular, SQL Server"
                },
                new PortfolioItem
                {
                    Id = 3,
                    Title = "Online Book Management System",
                    Description = "Web application for online book management using repository pattern architecture with full CRUD operations.",
                    Category = "Web Application",
                    ImageUrl = "/images/book-system.jpg",
                    ProjectUrl = "#",
                    DisplayOrder = 3,
                    IsFeatured = true,
                    ProjectDate = fixedDate.AddMonths(-9),
                    Technologies = "ASP.NET Core MVC, EF Core, Web API, SQL, Bootstrap"
                },
                new PortfolioItem
                {
                    Id = 4,
                    Title = "E-Education Platform (LMS)",
                    Description = "Learning Management System with JWT authentication, role-based access, and interactive course management.",
                    Category = "Education Platform",
                    ImageUrl = "/images/lms-system.jpg",
                    ProjectUrl = "#",
                    DisplayOrder = 4,
                    IsFeatured = true,
                    ProjectDate = fixedDate.AddMonths(-12),
                    Technologies = "ASP.NET Web API, JWT, Angular, TypeScript, Bootstrap 5"
                },
                new PortfolioItem
                {
                    Id = 5,
                    Title = "E-Shopping Platform",
                    Description = "Web-based online store application using Object-Oriented Programming concepts in C# and .NET Framework.",
                    Category = "E-commerce",
                    ImageUrl = "/images/shopping-platform.jpg",
                    ProjectUrl = "#",
                    DisplayOrder = 5,
                    IsFeatured = false,
                    ProjectDate = fixedDate.AddMonths(-15),
                    Technologies = "C#, .NET Framework, Windows Forms, SQL Server"
                }
            );

            // Education from your CV
            modelBuilder.Entity<Education>().HasData(
                new Education
                {
                    Id = 1,
                    Degree = "Bachelor of Science in Computer Science",
                    Institution = "Arid Agriculture University",
                    Period = "Sep 2020 – April 2024",
                    Description = "Graduated with focus on software engineering and web technologies.",
                    DisplayOrder = 1
                }
            );

            // Certifications from your CV
            modelBuilder.Entity<Certification>().HasData(
                new Certification
                {
                    Id = 1,
                    Title = "2-year Experience Certificate",
                    Issuer = "Quad Trum Technologies",
                    Year = "2025",
                    Description = ".NET Development Professional",
                    DisplayOrder = 1
                },
                new Certification
                {
                    Id = 2,
                    Title = "Microsoft Dynamics CRM Internship",
                    Issuer = "Cloud Surge",
                    Year = "2024",
                    Description = "3-month intensive training",
                    DisplayOrder = 2
                },
                new Certification
                {
                    Id = 3,
                    Title = "Web Technology Certificate",
                    Issuer = "Professional Training",
                    Year = "2023",
                    Description = "3 months web development training",
                    DisplayOrder = 3
                },
                new Certification
                {
                    Id = 4,
                    Title = "Graphic Designer Certificate",
                    Issuer = "Design Institute",
                    Year = "2022",
                    Description = "3 months graphic design training",
                    DisplayOrder = 4
                }
            );
        }
    }
}
