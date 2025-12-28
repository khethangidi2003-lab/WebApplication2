using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Configuration;

namespace WebApplication2.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Simple method to send email
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            // For development, we'll just log the email
            Console.WriteLine($"=== EMAIL NOTIFICATION ===");
            Console.WriteLine($"To: {toEmail}");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Body: {body}");
            Console.WriteLine($"==========================");

            // In production, you would uncomment and configure this:
            /*
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("Library System", _configuration["Email:Sender"]));
            email.To.Add(new MailboxAddress("", toEmail));
            email.Subject = subject;
            email.Body = new TextPart("plain") { Text = body };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_configuration["Email:SmtpServer"], 
                int.Parse(_configuration["Email:Port"]), 
                MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_configuration["Email:Username"], 
                _configuration["Email:Password"]);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
            */
        }

        // Send due date reminder
        public async Task SendDueDateReminder(string memberName, string memberEmail,
            string bookTitle, DateTime dueDate, bool isOverdue = false)
        {
            var subject = isOverdue
                ? $"URGENT: Book Overdue - {bookTitle}"
                : $"Reminder: Book Due Soon - {bookTitle}";

            var days = isOverdue
                ? $"{(DateTime.Now - dueDate).Days} days ago"
                : $"in {(dueDate - DateTime.Now).Days} days";

            var body = $"""
                Dear {memberName},

                {(isOverdue ? "URGENT: Your book is OVERDUE!" : "Friendly reminder: Your book is due soon!")}

                Book: {bookTitle}
                Due Date: {dueDate:dd MMMM yyyy}
                Status: Due {days}

                {(isOverdue
                    ? "Please return the book as soon as possible to avoid additional late fees."
                    : "Please return or renew the book before the due date.")}

                Late fee: R5 per day

                Thank you,
                Library Management System
                """;

            await SendEmailAsync(memberEmail, subject, body);
        }

        // Send welcome email to new members
        public async Task SendWelcomeEmail(string memberName, string memberEmail)
        {
            var subject = "Welcome to Our Library!";

            var body = $"""
                Dear {memberName},

                Welcome to our library community!

                Your membership has been successfully activated. 
                You can now borrow books from our collection.

                Library Rules:
                • Books are borrowed for 14 days
                • Late fee: R5 per day
                • Maximum 3 books at a time
                • Please bring your ID when borrowing

                Happy reading!

                Best regards,
                Library Management System
                """;

            await SendEmailAsync(memberEmail, subject, body);
        }
    }
}