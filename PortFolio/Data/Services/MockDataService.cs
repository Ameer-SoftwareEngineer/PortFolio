using PortFolio.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PortFolio.Data.Services
{
    public class MockDataService : IPortfolioRepository
    {
        public Task<List<WorkExperience>> GetWorkExperiencesAsync()
        {
            var list = new List<WorkExperience>
            {
                new WorkExperience
                {
                    Id = 1,
                    Title = "Software Developer",
                    Company = "Quadtrum Technologies",
                    Period = "July 2024 – July 2025",
                    Description = "Developed enterprise-grade applications using .NET Core, XAF and ABP.IO.",
                    DisplayOrder = 1
                },
                new WorkExperience
                {
                    Id = 2,
                    Title = "Intern - Microsoft Dynamics 365",
                    Company = "Cloud Surge",
                    Period = "3 Months Internship",
                    Description = "Hands-on experience with Microsoft Dynamics 365 CRM customization.",
                    DisplayOrder = 2
                }
            };
            return Task.FromResult(list);
        }

        public Task<List<ClientTestimonial>> GetTestimonialsAsync()
        {
            var list = new List<ClientTestimonial>
            {
                new ClientTestimonial
                {
                    Id = 1,
                    Name = "Shahrukh Bhatti",
                    Feedback = "Ameer is a dedicated software engineer with strong .NET skills.",
                    Position = "CTO at Quadtrum Technologies",
                    Rating = 5
                }
            };
            return Task.FromResult(list);
        }

        public Task<List<PortfolioItem>> GetPortfolioItemsAsync()
        {
            var list = new List<PortfolioItem>
            {
                new PortfolioItem
                {
                    Id = 1,
                    Title = "XAF MaintMan – Equipment Maintenance System",
                    Category = "Enterprise Application",
                    Description = "Cross-platform app for equipment lifecycle tracking.",
                    Technologies = "DevExpress XAF, .NET 8, Blazor, SQL Server"
                },
                new PortfolioItem
                {
                    Id = 2,
                    Title = "ABP.IO BlueSkyTrail – Modular SaaS Web App",
                    Category = "SaaS Application",
                    Description = "Multi-tenant Security management system with role-based access control.",
                    Technologies = "ABP.IO, .NET Core, Angular, SQL Server"
                }
            };
            return Task.FromResult(list);
        }

        public Task<List<PortfolioItem>> GetAllPortfolioItemsAsync()
        {
            return GetPortfolioItemsAsync();
        }

        public Task<List<Education>> GetEducationsAsync()
        {
            var list = new List<Education>
            {
                new Education
                {
                    Id = 1,
                    Degree = "Bachelor of Science in Computer Science",
                    Institution = "Arid Agriculture University",
                    Period = "Sep 2020 – April 2024",
                    Description = "Graduated with focus on software engineering and web technologies."
                }
            };
            return Task.FromResult(list);
        }

        public Task<List<Certification>> GetCertificationsAsync()
        {
            var list = new List<Certification>
            {
                new Certification
                {
                    Id = 1,
                    Title = "2-year Experience Certificate",
                    Issuer = "Quad Trum Technologies",
                    Year = "2025",
                    Description = ".NET Development Professional"
                },
                new Certification
                {
                    Id = 2,
                    Title = "Microsoft Dynamics CRM Internship",
                    Issuer = "Cloud Surge",
                    Year = "2024",
                    Description = "3-month intensive training"
                }
            };
            return Task.FromResult(list);
        }
    }
}