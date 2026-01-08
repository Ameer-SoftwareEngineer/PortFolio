namespace PortFolio.Models.ViewModel
{
    public class PortfolioViewModel
    {
        public string Name { get; set; } = "Ameer Maavia";
        public string Title { get; set; } = "Software Engineer | Backend Developer";
        public string Tagline { get; set; } = "Developing With a Passion While Exploring The World of .NET";
        public List<WorkExperience> WorkExperiences { get; set; }
        public List<ClientTestimonial> Testimonials { get; set; }
        public List<PortfolioItem> PortfolioItems { get; set; }
    }
}
