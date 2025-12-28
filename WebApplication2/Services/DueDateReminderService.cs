using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApplication2.Data;

namespace WebApplication2.Services
{
    public class DueDateReminderService
    {
        private readonly LibraryContext _context;
        private readonly EmailService _emailService;
        private readonly ILogger<DueDateReminderService> _logger;

        public DueDateReminderService(LibraryContext context, EmailService emailService,
            ILogger<DueDateReminderService> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        // Check for due dates and send reminders
        public async Task CheckDueDatesAsync()
        {
            try
            {
                _logger.LogInformation("Checking for due date reminders...");

                // Get books due tomorrow (1 day reminder)
                var dueTomorrow = await _context.BorrowRecords
                    .Include(br => br.Book)
                    .Include(br => br.Member)
                    .Where(br => !br.IsReturned &&
                          br.DueDate.Date == DateTime.Now.AddDays(1).Date)
                    .ToListAsync();

                foreach (var record in dueTomorrow)
                {
                    if (!string.IsNullOrEmpty(record.Member?.Email))
                    {
                        await _emailService.SendDueDateReminder(
                            $"{record.Member.FirstName} {record.Member.LastName}",
                            record.Member.Email,
                            record.Book.Title,
                            record.DueDate,
                            isOverdue: false);

                        _logger.LogInformation($"Sent reminder for '{record.Book.Title}' to {record.Member.Email}");
                    }
                }

                // Get overdue books (already past due date)
                var overdue = await _context.BorrowRecords
                    .Include(br => br.Book)
                    .Include(br => br.Member)
                    .Where(br => !br.IsReturned &&
                          br.DueDate.Date < DateTime.Now.Date)
                    .ToListAsync();

                foreach (var record in overdue)
                {
                    if (!string.IsNullOrEmpty(record.Member?.Email))
                    {
                        await _emailService.SendDueDateReminder(
                            $"{record.Member.FirstName} {record.Member.LastName}",
                            record.Member.Email,
                            record.Book.Title,
                            record.DueDate,
                            isOverdue: true);

                        _logger.LogInformation($"Sent overdue notice for '{record.Book.Title}' to {record.Member.Email}");
                    }
                }

                _logger.LogInformation($"Sent {dueTomorrow.Count} reminders and {overdue.Count} overdue notices");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking due dates");
            }
        }

        // Manual trigger from controller
        public async Task<ReminderReport> SendManualRemindersAsync()
        {
            var report = new ReminderReport();

            await CheckDueDatesAsync();

            // Get counts for report
            report.RemindersSent = await _context.BorrowRecords
                .CountAsync(br => !br.IsReturned &&
                       br.DueDate.Date == DateTime.Now.AddDays(1).Date);

            report.OverdueNotices = await _context.BorrowRecords
                .CountAsync(br => !br.IsReturned &&
                       br.DueDate.Date < DateTime.Now.Date);

            report.CheckedAt = DateTime.Now;

            return report;
        }
    }

    public class ReminderReport
    {
        public int RemindersSent { get; set; }
        public int OverdueNotices { get; set; }
        public DateTime CheckedAt { get; set; }
    }
}