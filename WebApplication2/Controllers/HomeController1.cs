using Microsoft.AspNetCore.Mvc;
using WebApplication2.Services;

namespace WebApplication2.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly DueDateReminderService _reminderService;
        private readonly EmailService _emailService;

        public NotificationsController(DueDateReminderService reminderService, EmailService emailService)
        {
            _reminderService = reminderService;
            _emailService = emailService;
        }

        // GET: /Notifications
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Notifications/SendReminders
        [HttpPost]
        public async Task<IActionResult> SendReminders()
        {
            try
            {
                var report = await _reminderService.SendManualRemindersAsync();

                TempData["SuccessMessage"] =
                    $"Sent {report.RemindersSent} reminders and {report.OverdueNotices} overdue notices.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error sending reminders: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // GET: /Notifications/TestEmail
        public async Task<IActionResult> TestEmail(string email = "test@example.com")
        {
            try
            {
                await _emailService.SendDueDateReminder(
                    "Test Member",
                    email,
                    "Test Book Title",
                    DateTime.Now.AddDays(2),
                    isOverdue: false);

                TempData["SuccessMessage"] = $"Test email sent to {email}. Check console for output.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }

            return RedirectToAction("Index");
        }
    }
}