using Library_Management_System_Enhancement.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System_Enhancement.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }
        
        public DbSet<Book> Books { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure Book entity
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
                entity.Property(b => b.Author).IsRequired().HasMaxLength(100);
                entity.Property(b => b.ISBN).HasMaxLength(20);
                entity.Property(b => b.Genre).HasMaxLength(50);
            });
            
            // Configure BookCopy entity
            modelBuilder.Entity<BookCopy>(entity =>
            {
                entity.HasKey(bc => bc.Id);
                entity.Property(bc => bc.Condition).IsRequired().HasMaxLength(50);
                entity.Property(bc => bc.Source).HasMaxLength(100);
                
                // Configure relationship
                entity.HasOne(bc => bc.Book)
                      .WithMany(b => b.BookCopies)
                      .HasForeignKey(bc => bc.BookId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
