
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Company Company { get; set; } = null!;

        public ICollection<Product> Products { get; set; }
            = new List<Product>();
    }
}
