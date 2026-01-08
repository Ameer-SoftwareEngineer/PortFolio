using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortFolio.Data.Db;
using PortFolio.Data.Services;
using PortFolio.Models;
using PortFolio.Models.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PortFolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly IPortfolioRepository _repository;
        private readonly ApplicationDbContext _context;

        public HomeController(IPortfolioRepository repository, ApplicationDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        // 1. Home Page (Index)
        public async Task<IActionResult> Index()
        {
            var workExperiences = await _repository.GetWorkExperiencesAsync();
            var testimonials = await _repository.GetTestimonialsAsync();
            var portfolioItems = await _repository.GetPortfolioItemsAsync();

            var viewModel = new PortfolioViewModel
            {
                Name = "Ameer Maavia",
                Title = "Software Engineer | Backend Developer",
                Tagline = "Developing With a Passion While Exploring The World of .NET",
                WorkExperiences = workExperiences.Take(2).ToList(),
                Testimonials = testimonials,
                PortfolioItems = portfolioItems.Take(3).ToList()
            };

            ViewData["Title"] = "Ameer Maavia - Software Engineer";
            return View(viewModel);
        }

        // 2. Work Experience & Education Page
        public async Task<IActionResult> WorkExperience()
        {
            var workExperiences = await _context.WorkExperiences
                .OrderByDescending(e => e.DisplayOrder)
                .ToListAsync();

            var educations = await _context.Educations
                .OrderBy(e => e.DisplayOrder)
                .ToListAsync();

            var certifications = await _context.Certifications
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            var viewModel = new WorkExperiencePageViewModel
            {
                WorkExperiences = workExperiences,
                Educations = educations,
                Certifications = certifications,
                PageDescription = "Explore my professional journey, education background and certifications in software development."
            };

            ViewData["Title"] = "Work Experience & Education";
            return View(viewModel);
        }

        // 3. Portfolio Page
        public async Task<IActionResult> Portfolio()
        {
            var portfolioItems = await _repository.GetAllPortfolioItemsAsync();

            var viewModel = new PortfolioPageViewModel
            {
                PortfolioItems = portfolioItems,
                Categories = portfolioItems.Select(p => p.Category).Distinct().ToList()
            };

            ViewData["Title"] = "My Projects Portfolio";
            return View(viewModel);
        }

        // 4. About Page
        public IActionResult About()
        {
            var viewModel = new AboutPageViewModel
            {
                Name = "Ameer Maavia",
                Title = "Software Engineer | Backend Developer",
                ProfileImageUrl = "/NewFolder/Ameer-Maavia.jpeg", 
                Bio = "Software Engineer specializing in .NET backend development with hands-on experience in XAF (DevExpress) for cross-platform apps and ABP.IO for modular SaaS. Proven track record of optimizing databases (30% faster queries), automating CI/CD and building Blazor-integrated solutions. Committed to scalability, security and clean architecture.",
                Email = "amaavia302@gmail.com",
                Phone = "03066505946",
                Location = "Islamabad, Pakistan",
                LinkedIn = "linkedin.com/in/ameer-maavia",
                TechnicalSkills = new List<string>
                {
                    "C#", "JavaScript", "TypeScript", "SQL", "HTML5/CSS3"
                },
                FrameworkSkills = new List<string>
                {
                    ".NET Core", "ASP.NET MVC", "Entity Framework",
                    "DevExpress XAF", "ABP.IO", "Web API"
                },
                DatabaseSkills = new List<string>
                {
                    "Microsoft SQL Server", "MySQL", "Database Optimization"
                },
                FrontendSkills = new List<string>
                {
                    "Blazor", "Bootstrap", "Razor Pages",
                    "HTML5", "CSS", "Responsive Web Design"
                },
                DevopsSkills = new List<string>
                {
                    "Azure (Learning)", "Docker", "Git",
                    "CI/CD Pipelines", "Visual Studio", "VS Code"
                },
                SoftSkills = new List<string>
                {
                    "Communication", "Presentation",
                    "Time Management", "Team Leadership"
                }
            };

            ViewData["Title"] = "About Ameer Maavia";
            return View(viewModel);
        }

        // Contact Form Handler
        [HttpPost]
        public async Task<IActionResult> Contact(string name, string email, string message)
        {
            // You can save to database or send email here
            TempData["SuccessMessage"] = "Thank you for your message! I'll get back to you soon.";
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}