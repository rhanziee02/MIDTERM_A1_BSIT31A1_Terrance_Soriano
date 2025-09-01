using System.ComponentModel.DataAnnotations;

namespace Library_Management_System_Enhancement.Models
{
    public class Book
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string? ISBN { get; set; }
        
        [StringLength(50)]
        public string? Genre { get; set; }
        
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;
        
        public string? Description { get; set; }
        
        // Navigation property
        public virtual ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();
    }
}
