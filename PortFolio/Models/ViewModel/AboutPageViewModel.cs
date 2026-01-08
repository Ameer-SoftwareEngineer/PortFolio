namespace PortFolio.Models.ViewModel
{
    public class AboutPageViewModel
    {
        public string Name { get; set; } = "Ameer Maavia";
        public string Title { get; set; } = "Software Engineer | Backend Developer";
        public string Bio { get; set; } = "Software Engineer specializing in .NET backend development with hands-on experience in XAF (DevExpress) for cross-platform apps and ABP.IO for modular SaaS. Proven track record of optimizing databases (30% faster queries), automating CI/CD and building Blazor-integrated solutions. Committed to scalability, security and clean architecture.";
        public string Email { get; set; } = "amaavia302@gmail.com";
        public string Phone { get; set; } = "03066505946";
        public string Location { get; set; } = "Islamabad, Pakistan";
        public string LinkedIn { get; set; } = "linkedin.com/in/ameer-maavia";
        public List<string> TechnicalSkills { get; set; }
        public List<string> FrameworkSkills { get; set; }
        public List<string> DatabaseSkills { get; set; }
        public List<string> FrontendSkills { get; set; }
        public List<string> DevopsSkills { get; set; }
        public List<string> SoftSkills { get; set; }
        public string PageTitle { get; set; } = "About Me";
        public string PageDescription { get; set; } = "Learn more about my skills and background";
        public string ProfileImageUrl { get; set; } = "/NewFolder/Ameer-Maavia.jpeg";

    }
}
