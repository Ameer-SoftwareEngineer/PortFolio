using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortFolio.Models
{
    public class ClientTestimonial
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(max)")]
        public string Feedback { get; set; }

        [StringLength(100)]
        public string Position { get; set; }

        public int Rating { get; set; } = 5; // 1-5 stars

        public bool IsApproved { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
