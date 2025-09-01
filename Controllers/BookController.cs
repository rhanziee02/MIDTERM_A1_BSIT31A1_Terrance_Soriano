using Library_Management_System_Enhancement.Models;
using Library_Management_System_Enhancement.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System_Enhancement.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BookController> _logger;
        
        public BookController(IBookService bookService, ILogger<BookController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }
        
        // GET: Book
        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllBooksAsync();
            return View(books);
        }
        
        // GET: Book/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            
            return View(book);
        }
        
        // GET: Book/Add
        public IActionResult Add()
        {
            return View(new AddBookViewModel());
        }
        
        // POST: Book/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(AddBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            
            try
            {
                var book = await _bookService.AddBookAsync(model);
                TempData["SuccessMessage"] = $"Book '{book.Title}' has been added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding book");
                ModelState.AddModelError("", "An error occurred while adding the book. Please try again.");
                return View(model);
            }
        }
        
        // DELETE: Book/Delete/5
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _bookService.DeleteBookAsync(id);
                if (result)
                {
                    return Ok(new { success = true, message = "Book deleted successfully" });
                }
                else
                {
                    return NotFound(new { success = false, message = "Book not found" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting book with ID {BookId}", id);
                return StatusCode(500, new { success = false, message = "An error occurred while deleting the book" });
            }
        }
        
        // POST: Book/AddCopy
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCopy(AddBookCopyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var book = await _bookService.GetBookByIdAsync(model.BookId);
                if (book == null)
                {
                    return NotFound();
                }
                
                // Return to Details view with validation errors
                TempData["ErrorMessage"] = "Please correct the errors in the form.";
                return RedirectToAction(nameof(Details), new { id = model.BookId });
            }
            
            try
            {
                await _bookService.AddBookCopyAsync(model);
                TempData["SuccessMessage"] = "Book copy has been added successfully!";
                return RedirectToAction(nameof(Details), new { id = model.BookId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding book copy");
                TempData["ErrorMessage"] = "An error occurred while adding the book copy. Please try again.";
                return RedirectToAction(nameof(Details), new { id = model.BookId });
            }
        }
    }
}
