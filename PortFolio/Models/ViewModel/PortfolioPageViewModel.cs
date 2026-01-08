namespace PortFolio.Models.ViewModel
{
    public class PortfolioPageViewModel
    {
        public List<PortfolioItem> PortfolioItems { get; set; }
        public List<string> Categories { get; set; }
        public string PageTitle { get; set; } = "My Portfolio";
        public string PageDescription { get; set; } = "Collection of my projects and work";
    }
}
