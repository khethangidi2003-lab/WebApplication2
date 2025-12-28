using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required")]
        public string Author { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        [Display(Name = "Year Published")]
        public int PublicationYear { get; set; }

        [Display(Name = "Total Copies")]
        [Range(1, 100, ErrorMessage = "Must have at least 1 copy")]
        public int TotalCopies { get; set; }

        [Display(Name = "Available Copies")]
        public int AvailableCopies { get; set; }

        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}