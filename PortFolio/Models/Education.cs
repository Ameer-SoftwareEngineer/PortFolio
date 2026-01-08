using System.ComponentModel.DataAnnotations;

namespace PortFolio.Models
{
    public class Education
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Degree { get; set; }

        [Required]
        [StringLength(200)]
        public string Institution { get; set; }

        [StringLength(50)]
        public string Period { get; set; }

        public string Description { get; set; }

        public int DisplayOrder { get; set; }
    }
}
