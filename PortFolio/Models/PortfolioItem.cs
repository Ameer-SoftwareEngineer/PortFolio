using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortFolio.Models
{
    public class PortfolioItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string Description { get; set; }

        [StringLength(500)]
        public string ImageUrl { get; set; }

        [StringLength(50)]
        public string Category { get; set; }

        [StringLength(500)]
        public string ProjectUrl { get; set; }

        public DateTime ProjectDate { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsFeatured { get; set; }

        [StringLength(200)]
        public string Technologies { get; set; } // Add this property
    }
}
