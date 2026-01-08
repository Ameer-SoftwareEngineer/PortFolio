namespace PortFolio.Models.ViewModel
{
    public class WorkExperiencePageViewModel
    {
        public List<WorkExperience> WorkExperiences { get; set; }
        public List<Education> Educations { get; set; }
        public List<Certification> Certifications { get; set; }
        public string PageTitle { get; set; } = "Work Experience & Education";
        public string PageDescription { get; set; } = "My professional journey, education and certifications";
    }
}
