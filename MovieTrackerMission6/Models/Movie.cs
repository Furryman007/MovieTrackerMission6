using System.ComponentModel.DataAnnotations;

namespace MovieTrackerMission6.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        // Spreadsheet sometimes has ranges (e.g., 2001-2002), so string is safest
        [Required]
        [StringLength(20)]
        public string Year { get; set; } = string.Empty;

        [Required]
        public string Director { get; set; } = string.Empty;

        // Assignment requires dropdown: G, PG, PG-13, R
        [Required]
        public string Rating { get; set; } = string.Empty;

        // Not required
        public bool? Edited { get; set; }

        // Not required
        [Display(Name = "Lent To")]
        public string? LentTo { get; set; }

        // Not required, max 25 chars
        [StringLength(25, ErrorMessage = "Notes must be 25 characters or less.")]
        public string? Notes { get; set; }
    }
}
