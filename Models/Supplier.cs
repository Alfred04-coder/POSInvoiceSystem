
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        [StringLength(150)]
        public string SupplierName { get; set; } = string.Empty;

        [StringLength(30)]
        public string? PhoneNumber { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Company Company { get; set; } = null!;
    }
}
