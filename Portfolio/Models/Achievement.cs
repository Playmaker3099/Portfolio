using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class Achievement
    {
        [Key]
        public int Id { get; set; }

        [StringLength(300)]
        public string Achievement_Name { get; set; }
        public bool Achievement_IsCompleted { get; set; }
        [StringLength(300)]
        public string Achievement_Institute {  get; set; }

        public int Achievement_Year { get; set; }
    }
}
