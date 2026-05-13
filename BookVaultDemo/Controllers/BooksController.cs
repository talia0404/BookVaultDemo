using BookVaultDemo.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookVaultDemo.Controllers
{
    public class BooksController : Controller
    {
        private readonly BookVaultContext _context;

        public BooksController(BookVaultContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Include(b => b.Genre)
                .ToListAsync();

            return View(books);
        }
    }
}