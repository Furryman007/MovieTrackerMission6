using System.ComponentModel.DataAnnotations;

namespace MovieTrackerMission6.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        // REQUIRED: CategoryId exists in Joel's DB (NOT "Category" string)
        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // REQUIRED
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;

        // REQUIRED + must be >= 1888
        [Required(ErrorMessage = "Year is required.")]
        [Range(1888, 3000, ErrorMessage = "Year must be 1888 or later.")]
        public int Year { get; set; }

        public string? Director { get; set; }

        public string? Rating { get; set; }

        // REQUIRED by assignment: force user to choose (dropdown)
        [Required(ErrorMessage = "Edited is required.")]
        public bool? Edited { get; set; }

        // REQUIRED by assignment: force user to choose (dropdown)
        [Required(ErrorMessage = "Copied to Plex is required.")]
        [Display(Name = "Copied To Plex")]
        public bool? CopiedToPlex { get; set; }

        [Display(Name = "Lent To")]
        public string? LentTo { get; set; }

        [StringLength(25, ErrorMessage = "Notes must be 25 characters or less.")]
        public string? Notes { get; set; }
    }
}