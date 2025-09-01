using System.ComponentModel.DataAnnotations;

namespace Library_Management_System_Enhancement.Models
{
    public class AddBookCopyViewModel
    {
        public int BookId { get; set; }
        
        [Display(Name = "Cover Image URL")]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string? CoverImageUrl { get; set; }
        
        [Required(ErrorMessage = "Condition is required")]
        [StringLength(50, ErrorMessage = "Condition cannot exceed 50 characters")]
        [Display(Name = "Condition")]
        public string Condition { get; set; } = string.Empty;
        
        [StringLength(100, ErrorMessage = "Source cannot exceed 100 characters")]
        [Display(Name = "Source")]
        public string? Source { get; set; }
    }
}
