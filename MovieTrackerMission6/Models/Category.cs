using System.ComponentModel.DataAnnotations;

namespace MovieTrackerMission6.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public string CategoryName { get; set; } = string.Empty;

        // Navigation (optional but useful)
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}