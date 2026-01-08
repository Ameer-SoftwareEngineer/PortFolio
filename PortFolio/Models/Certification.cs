using System.ComponentModel.DataAnnotations;

namespace PortFolio.Models
{
    public class Certification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(200)]
        public string Issuer { get; set; }

        [StringLength(20)]
        public string Year { get; set; }

        public string Description { get; set; }

        public int DisplayOrder { get; set; }
    }
}
