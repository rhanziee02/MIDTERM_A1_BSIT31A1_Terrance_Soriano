using System.ComponentModel.DataAnnotations;

namespace Library_Management_System_Enhancement.Models
{
    public class BookCopy
    {
        public int Id { get; set; }
        
        public int BookId { get; set; }
        
        public string? CoverImageUrl { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Condition { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? Source { get; set; }
        
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;
        
        public bool IsAvailable { get; set; } = true;
        
        // Navigation property
        public virtual Book Book { get; set; } = null!;
    }
}
