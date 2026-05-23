using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class Blog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public bool isPublished { get; set; } = false;

        public DateTime? PublishedDate { get; set; }
    }
}
