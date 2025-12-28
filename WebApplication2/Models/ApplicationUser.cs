// Models/ApplicationUser.cs
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using WebApplication2.Models;

namespace LibrarySystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        // Additional properties for Members
        public string? MemberId { get; set; } // Could link to your Member model
        public DateTime? DateOfBirth { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        // Navigation property to Member model (if you want to link)
        public virtual Member? Member { get; set; }
    }
}