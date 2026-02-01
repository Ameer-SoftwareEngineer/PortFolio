using PortFolio.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PortFolio.Data.Services
{
    public class MockDataService : IPortfolioRepository
    {
        private readonly List<WorkExperience> _workExp = new()
        {
            new() { Id=1, Title="Software Developer", Company="Quadtrum", Period="2024-2025", DisplayOrder=1 },
            new() { Id=2, Title="Intern", Company="Cloud Surge", Period="3 Months", DisplayOrder=2 }
        };

        private readonly List<PortfolioItem> _portfolio = new()
        {
            new() { Id=1, Title="XAF MaintMan", Category="Enterprise", DisplayOrder=1 },
            new() { Id=2, Title="ABP.IO SaaS", Category="SaaS", DisplayOrder=2 }
        };

        private readonly List<ClientTestimonial> _testimonials = new()
        {
            new() { Id=1, Name="Shahrukh", Feedback="Great work", Position="CTO" }
        };

        private readonly List<Education> _education = new()
        {
            new() { Id=1, Degree="BSCS", Institution="Arid University", DisplayOrder=1 }
        };

        private readonly List<Certification> _certifications = new()
        {
            new() { Id=1, Title="2-year Exp", Issuer="Quad Trum", DisplayOrder=1 },
            new() { Id=2, Title="Dynamics CRM", Issuer="Cloud Surge", DisplayOrder=2 }
        };

        public Task<List<WorkExperience>> GetWorkExperiencesAsync()
            => Task.FromResult(_workExp);

        public Task<List<ClientTestimonial>> GetTestimonialsAsync()
            => Task.FromResult(_testimonials);

        public Task<List<PortfolioItem>> GetPortfolioItemsAsync()
            => Task.FromResult(_portfolio);

        public Task<List<PortfolioItem>> GetAllPortfolioItemsAsync()
            => Task.FromResult(_portfolio);

        public Task<List<Education>> GetEducationsAsync()
            => Task.FromResult(_education);

        public Task<List<Certification>> GetCertificationsAsync()
            => Task.FromResult(_certifications);
    }
}