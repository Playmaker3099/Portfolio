using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(80)]
        public string Name { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }

        [StringLength(300)]
        public string? Tag1 { get; set; }

        [StringLength(300)]
        public string? Tag2 { get; set; }

        [StringLength(300)]
        public string? Tag3 { get; set; }

        [Url]
        [StringLength(300)]
        public string? Link { get; set; }
    }
}
