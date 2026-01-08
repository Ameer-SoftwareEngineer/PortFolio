using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortFolio.Models
{
    public class WorkExperience
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(100)]
        public string Company { get; set; }

        [Required]
        [StringLength(50)]
        public string Period { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string Description { get; set; }

        public int DisplayOrder { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
