using Microsoft.EntityFrameworkCore;
using PortFolio.Data.Db;
using PortFolio.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PortFolio.Data.Services
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly ApplicationDbContext _context;

        public PortfolioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<WorkExperience>> GetWorkExperiencesAsync()
        {
            return await _context.WorkExperiences
                .OrderBy(e => e.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<ClientTestimonial>> GetTestimonialsAsync()
        {
            return await _context.Testimonials
                .Where(t => t.IsApproved)
                .OrderByDescending(t => t.Rating)
                .Take(3)
                .ToListAsync();
        }

        public async Task<List<PortfolioItem>> GetPortfolioItemsAsync()
        {
            return await _context.PortfolioItems
                .Where(p => p.IsFeatured)
                .OrderBy(p => p.DisplayOrder)
                .Take(6)
                .ToListAsync();
        }

        public async Task<List<PortfolioItem>> GetAllPortfolioItemsAsync()
        {
            return await _context.PortfolioItems
                .OrderBy(p => p.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<Education>> GetEducationsAsync()
        {
            return await _context.Educations
                .OrderBy(e => e.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<Certification>> GetCertificationsAsync()
        {
            return await _context.Certifications
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
        }
    }
}