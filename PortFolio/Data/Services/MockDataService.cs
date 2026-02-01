using PortFolio.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PortFolio.Data.Services
{
    public class MockDataService : IPortfolioRepository
    {
        public Task<List<WorkExperience>> GetWorkExperiencesAsync()
        {
            var data = new List<WorkExperience>
            {
                new() { Id = 1, Title = "Software Developer", Company = "Quadtrum Technologies", Period = "July 2024 – July 2025" },
                new() { Id = 2, Title = "Intern - Microsoft Dynamics 365", Company = "Cloud Surge", Period = "3 Months Internship" }
            };
            return Task.FromResult(data);
        }

        public Task<List<ClientTestimonial>> GetTestimonialsAsync()
        {
            var data = new List<ClientTestimonial>
            {
                new() { Id = 1, Name = "Shahrukh Bhatti", Feedback = "Ameer is a dedicated software engineer", Position = "CTO" }
            };
            return Task.FromResult(data);
        }

        public Task<List<PortfolioItem>> GetPortfolioItemsAsync()
        {
            var data = new List<PortfolioItem>
            {
                new() { Id = 1, Title = "XAF MaintMan", Category = "Enterprise", Description = "Equipment Maintenance System" },
                new() { Id = 2, Title = "ABP.IO BlueSkyTrail", Category = "SaaS", Description = "Modular SaaS Web App" }
            };
            return Task.FromResult(data);
        }

        public Task<List<PortfolioItem>> GetAllPortfolioItemsAsync()
        {
            return GetPortfolioItemsAsync();
        }

        public Task<List<Education>> GetEducationsAsync()
        {
            var data = new List<Education>
            {
                new() { Id = 1, Degree = "BSCS", Institution = "Arid Agriculture University" }
            };
            return Task.FromResult(data);
        }

        public Task<List<Certification>> GetCertificationsAsync()
        {
            var data = new List<Certification>
            {
                new() { Id = 1, Title = "2-year Experience Certificate", Issuer = "Quad Trum Technologies" },
                new() { Id = 2, Title = "Microsoft Dynamics CRM Internship", Issuer = "Cloud Surge" }
            };
            return Task.FromResult(data);
        }
    }
}