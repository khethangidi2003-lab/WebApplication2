using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class BorrowController : Controller
    {
        private readonly LibraryContext _context;

        public BorrowController(LibraryContext context)
        {
            _context = context;
        }

        // GET: /Borrow - Show borrowing dashboard
        public async Task<IActionResult> Index()
        {
            // Get data for dashboard
            var availableBooks = await _context.Books
                .Where(b => b.AvailableCopies > 0)
                .ToListAsync();

            var activeMembers = await _context.Members.ToListAsync();

            var activeBorrowings = await _context.BorrowRecords
                .Where(br => !br.IsReturned)
                .ToListAsync();

            // Get book and member names for each borrowing
            var borrowingsWithDetails = new List<object>();

            foreach (var borrowing in activeBorrowings)
            {
                var book = await _context.Books.FindAsync(borrowing.BookId);
                var member = await _context.Members.FindAsync(borrowing.MemberId);

                borrowingsWithDetails.Add(new
                {
                    Id = borrowing.Id,
                    BookTitle = book?.Title ?? "Unknown Book",
                    MemberName = member != null ? $"{member.FirstName} {member.LastName}" : "Unknown Member",
                    BorrowDate = borrowing.BorrowDate,
                    DueDate = borrowing.DueDate,
                    IsOverdue = borrowing.DueDate < DateTime.Now
                });
            }

            ViewBag.AvailableBooks = availableBooks;
            ViewBag.ActiveMembers = activeMembers;
            ViewBag.ActiveBorrowings = borrowingsWithDetails;  // Now with names, not IDs

            return View();
        }

        // GET: /Borrow/Create - Show form to borrow a book
        public async Task<IActionResult> Create()
        {
            var availableBooks = await _context.Books
                .Where(b => b.AvailableCopies > 0)
                .ToListAsync();

            var members = await _context.Members.ToListAsync();

            ViewBag.AvailableBooks = availableBooks;
            ViewBag.Members = members;

            return View();
        }

        // POST: /Borrow/Create - Process book borrowing
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int bookId, int memberId)
        {
            // Get book and member
            var book = await _context.Books.FindAsync(bookId);
            var member = await _context.Members.FindAsync(memberId);

            if (book == null || member == null)
            {
                TempData["ErrorMessage"] = "Invalid book or member selected.";
                return RedirectToAction(nameof(Create));
            }

            // Check if book is available
            if (book.AvailableCopies < 1)
            {
                TempData["ErrorMessage"] = "This book is no longer available.";
                return RedirectToAction(nameof(Create));
            }

            // Create borrow record
            var borrowRecord = new BorrowRecord
            {
                BookId = bookId,
                MemberId = memberId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14), // 2 weeks
                IsReturned = false
            };

            // Update book availability
            book.AvailableCopies -= 1;

            // Save changes
            _context.BorrowRecords.Add(borrowRecord);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Book '{book.Title}' successfully borrowed by {member.FirstName} {member.LastName}. Due: {borrowRecord.DueDate:dd MMM yyyy}";

            return RedirectToAction(nameof(Index));
        }

        // GET: /Borrow/Return - Show form to return a book
        public async Task<IActionResult> Return()
        {
            var activeBorrowings = await _context.BorrowRecords
                .Include(br => br.Book)  // This will work after we fix models
                .Include(br => br.Member) // This will work after we fix models
                .Where(br => !br.IsReturned)
                .ToListAsync();

            ViewBag.ActiveBorrowings = activeBorrowings;

            return View();
        }

        // POST: /Borrow/ProcessReturn - Process book return
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessReturn(int borrowRecordId)
        {
            var borrowRecord = await _context.BorrowRecords
                .Include(br => br.Book)  // This will work after we fix models
                .Include(br => br.Member) // This will work after we fix models
                .FirstOrDefaultAsync(br => br.Id == borrowRecordId);

            if (borrowRecord == null)
            {
                TempData["ErrorMessage"] = "Borrow record not found.";
                return RedirectToAction(nameof(Return));
            }

            // Mark as returned
            borrowRecord.ReturnDate = DateTime.Now;
            borrowRecord.IsReturned = true;

            // Calculate late fee if overdue
            if (borrowRecord.ReturnDate > borrowRecord.DueDate)
            {
                var daysLate = (borrowRecord.ReturnDate.Value - borrowRecord.DueDate).Days;
                borrowRecord.LateFee = daysLate * 5.00m; // R5 per day
            }

            // Update book availability
            borrowRecord.Book.AvailableCopies += 1;

            await _context.SaveChangesAsync();

            string message = $"Book '{borrowRecord.Book.Title}' returned by {borrowRecord.Member.FirstName}";
            if (borrowRecord.LateFee > 0)
            {
                message += $". Late fee: R{borrowRecord.LateFee}";
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }
    }
}