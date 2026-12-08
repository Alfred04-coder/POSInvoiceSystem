
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.Models
{
    public class Company
    {
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Business name is required.")]
        [StringLength(150)]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Business type is required.")]
        [StringLength(50)]
        public string BusinessType { get; set; } = "General";

        [StringLength(50)]
        public string? RegistrationNumber { get; set; }

        [StringLength(30)]
        public string? PhoneNumber { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(500)]
        public string? LogoPath { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Branch> Branches { get; set; }
            = new List<Branch>();

        public ICollection<ApplicationUser> Users { get; set; }
            = new List<ApplicationUser>();
    }
}
