using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class Certification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(300)]
        public string Title { get; set; }

        [StringLength(300)]
        public string? Issuer { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }
        public int Year { get; set; }

        [Url]
        [StringLength(300)]
        public string? Link { get; set; }
    }
}
