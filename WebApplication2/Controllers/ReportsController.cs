using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class ReportsController : Controller
    {
        private readonly LibraryContext _context;

        public ReportsController(LibraryContext context)
        {
            _context = context;
        }

        // GET: /Reports
        public async Task<IActionResult> Index()
        {
            // Basic stats
            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.TotalMembers = await _context.Members.CountAsync();
            ViewBag.TotalBorrowings = await _context.BorrowRecords.CountAsync();

            // Overdue books
            ViewBag.OverdueBooks = await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.Member)
                .Where(br => !br.IsReturned && br.DueDate < DateTime.Now)
                .ToListAsync();

            // Most borrowed books (simplified - without grouping for now)
            var allBooks = await _context.Books.ToListAsync();
            var borrowCounts = new Dictionary<int, int>();

            var recentBorrows = await _context.BorrowRecords
                .Where(br => br.BorrowDate >= DateTime.Now.AddDays(-30))
                .ToListAsync();

            foreach (var borrow in recentBorrows)
            {
                if (borrowCounts.ContainsKey(borrow.BookId))
                    borrowCounts[borrow.BookId]++;
                else
                    borrowCounts[borrow.BookId] = 1;
            }

            var popularBooks = new List<object>();
            foreach (var book in allBooks)
            {
                if (borrowCounts.ContainsKey(book.Id))
                {
                    popularBooks.Add(new
                    {
                        Book = book,
                        BorrowCount = borrowCounts[book.Id]
                    });
                }
            }

            ViewBag.MostBorrowedBooks = popularBooks
                .OrderByDescending(x => ((dynamic)x).BorrowCount)
                .Take(5)
                .ToList();

            // Recent activity
            ViewBag.RecentActivity = await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.Member)
                .OrderByDescending(br => br.BorrowDate)
                .Take(10)
                .ToListAsync();

            return View();
        }

        // GET: /Reports/Overdue
        public async Task<IActionResult> Overdue()
        {
            var overdueBooks = await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.Member)
                .Where(br => !br.IsReturned && br.DueDate < DateTime.Now)
                .OrderBy(br => br.DueDate)
                .ToListAsync();

            ViewBag.OverdueBooks = overdueBooks;
            return View();
        }

        // GET: /Reports/Popular
        public async Task<IActionResult> Popular()
        {
            var allBooks = await _context.Books.ToListAsync();
            var allBorrows = await _context.BorrowRecords.ToListAsync();

            var borrowCounts = new Dictionary<int, int>();
            foreach (var borrow in allBorrows)
            {
                if (borrowCounts.ContainsKey(borrow.BookId))
                    borrowCounts[borrow.BookId]++;
                else
                    borrowCounts[borrow.BookId] = 1;
            }

            var popularBooks = new List<object>();
            foreach (var book in allBooks)
            {
                if (borrowCounts.ContainsKey(book.Id))
                {
                    popularBooks.Add(new
                    {
                        Book = book,
                        BorrowCount = borrowCounts[book.Id]
                    });
                }
            }

            ViewBag.PopularBooks = popularBooks
                .OrderByDescending(x => ((dynamic)x).BorrowCount)
                .Take(20)
                .ToList();

            return View();
        }
    }
}