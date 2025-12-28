using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        // Foreign keys
        public int BookId { get; set; }
        public int MemberId { get; set; }

        // Dates
        public DateTime BorrowDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14);
        public DateTime? ReturnDate { get; set; }

        // Status
        public bool IsReturned { get; set; } = false;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal LateFee { get; set; } = 0;

        // Navigation properties - ADD THESE
        public Book Book { get; set; }
        public Member Member { get; set; }
    }
}