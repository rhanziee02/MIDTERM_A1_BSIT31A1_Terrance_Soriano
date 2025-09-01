using Library_Management_System_Enhancement.Data;
using Library_Management_System_Enhancement.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System_Enhancement.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext _context;
        
        public BookService(LibraryDbContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return await _context.Books
                .Include(b => b.BookCopies)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
        
        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.BookCopies)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
        
        public async Task<Book> AddBookAsync(AddBookViewModel bookViewModel)
        {
            var book = new Book
            {
                Title = bookViewModel.Title,
                Author = bookViewModel.Author,
                ISBN = bookViewModel.ISBN,
                Genre = bookViewModel.Genre,
                Description = bookViewModel.Description,
                DateAdded = DateTime.UtcNow
            };
            
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            
            return book;
        }
        
        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return false;
            }
            
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            
            return true;
        }
        
        public async Task<BookCopy> AddBookCopyAsync(AddBookCopyViewModel copyViewModel)
        {
            var bookCopy = new BookCopy
            {
                BookId = copyViewModel.BookId,
                CoverImageUrl = copyViewModel.CoverImageUrl,
                Condition = copyViewModel.Condition,
                Source = copyViewModel.Source,
                DateAdded = DateTime.UtcNow,
                IsAvailable = true
            };
            
            _context.BookCopies.Add(bookCopy);
            await _context.SaveChangesAsync();
            
            return bookCopy;
        }
        
        public async Task<IEnumerable<BookCopy>> GetBookCopiesAsync(int bookId)
        {
            return await _context.BookCopies
                .Where(bc => bc.BookId == bookId)
                .OrderBy(bc => bc.DateAdded)
                .ToListAsync();
        }
    }
}
