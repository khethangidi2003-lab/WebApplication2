using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class SearchController : Controller
    {
        private readonly LibraryContext _context;

        public SearchController(LibraryContext context)
        {
            _context = context;
        }

        // GET: /Search?query=searchterm
        public async Task<IActionResult> Index(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return View(new SearchResults
                {
                    Query = "",
                    Books = new List<Book>(),
                    Members = new List<Member>(),
                    Message = "Please enter a search term"
                });
            }

            // Normalize the query
            query = query.Trim().ToLower();

            // Search books
            var books = await _context.Books
                .Where(b =>
                    b.Title.ToLower().Contains(query) ||
                    b.Author.ToLower().Contains(query) ||
                    b.ISBN.ToLower().Contains(query))
                .Take(20) // Limit results
                .ToListAsync();

            // Search members
            var members = await _context.Members
                .Where(m =>
                    m.FirstName.ToLower().Contains(query) ||
                    m.LastName.ToLower().Contains(query) ||
                    m.Email.ToLower().Contains(query) ||
                    m.Phone.Contains(query))
                .Take(20) // Limit results
                .ToListAsync();

            var results = new SearchResults
            {
                Query = query,
                Books = books,
                Members = members,
                Message = $"Found {books.Count} books and {members.Count} members"
            };

            return View(results);
        }

        // Quick search for AJAX (optional)
        public async Task<IActionResult> QuickSearch(string term)
        {
            if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            {
                return Json(new { books = new List<object>(), members = new List<object>() });
            }

            term = term.Trim().ToLower();

            var books = await _context.Books
                .Where(b => b.Title.ToLower().Contains(term) || b.Author.ToLower().Contains(term))
                .Select(b => new {
                    id = b.Id,
                    title = b.Title,
                    author = b.Author,
                    type = "book"
                })
                .Take(5)
                .ToListAsync();

            var members = await _context.Members
                .Where(m => m.FirstName.ToLower().Contains(term) || m.LastName.ToLower().Contains(term))
                .Select(m => new {
                    id = m.Id,
                    name = $"{m.FirstName} {m.LastName}",
                    email = m.Email,
                    type = "member"
                })
                .Take(5)
                .ToListAsync();

            return Json(new { books, members });
        }
    }
}