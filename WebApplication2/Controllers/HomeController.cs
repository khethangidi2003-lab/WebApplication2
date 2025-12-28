using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly LibraryContext _context;

        public HomeController(ILogger<HomeController> logger, LibraryContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get library statistics
            var totalBooks = await _context.Books.CountAsync();
            var totalMembers = await _context.Members.CountAsync();
            var availableBooks = await _context.Books.SumAsync(b => b.AvailableCopies);
            var borrowedBooks = await _context.BorrowRecords.CountAsync(br => !br.IsReturned);

            ViewData["TotalBooks"] = totalBooks;
            ViewData["TotalMembers"] = totalMembers;
            ViewData["AvailableBooks"] = availableBooks;
            ViewData["BorrowedBooks"] = borrowedBooks;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}