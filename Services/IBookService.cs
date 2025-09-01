using Library_Management_System_Enhancement.Models;

namespace Library_Management_System_Enhancement.Services
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(int id);
        Task<Book> AddBookAsync(AddBookViewModel bookViewModel);
        Task<bool> DeleteBookAsync(int id);
        Task<BookCopy> AddBookCopyAsync(AddBookCopyViewModel copyViewModel);
        Task<IEnumerable<BookCopy>> GetBookCopiesAsync(int bookId);
    }
}
