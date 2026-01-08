using PortFolio.Models;

namespace PortFolio.Data.Services
{
    public interface IPortfolioRepository
    {
        Task<List<WorkExperience>> GetWorkExperiencesAsync();
        Task<List<ClientTestimonial>> GetTestimonialsAsync();
        Task<List<PortfolioItem>> GetPortfolioItemsAsync();
        Task<List<PortfolioItem>> GetAllPortfolioItemsAsync();
        Task<List<Education>> GetEducationsAsync();
        Task<List<Certification>> GetCertificationsAsync();
    }
}
