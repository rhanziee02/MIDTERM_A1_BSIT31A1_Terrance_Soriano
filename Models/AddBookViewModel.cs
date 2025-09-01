using System.ComponentModel.DataAnnotations;

namespace Library_Management_System_Enhancement.Models
{
    public class AddBookViewModel
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        [Display(Name = "Book Title")]
        public string Title { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Author is required")]
        [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters")]
        [Display(Name = "Author")]
        public string Author { get; set; } = string.Empty;
        
        [StringLength(20, ErrorMessage = "ISBN cannot exceed 20 characters")]
        [Display(Name = "ISBN")]
        public string? ISBN { get; set; }
        
        [StringLength(50, ErrorMessage = "Genre cannot exceed 50 characters")]
        [Display(Name = "Genre")]
        public string? Genre { get; set; }
        
        [Display(Name = "Description")]
        public string? Description { get; set; }
    }
}
