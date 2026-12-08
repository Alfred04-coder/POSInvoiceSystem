
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.Models
{
    public class ProductStock
    {
        public int ProductStockId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int BranchId { get; set; }

        [Required]
        public int ProductId { get; set; }

        public decimal QuantityInStock { get; set; } = 0;

        public decimal ReorderLevel { get; set; } = 5;

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Company Company { get; set; } = null!;

        public Branch Branch { get; set; } = null!;

        public Product Product { get; set; } = null!;
    }
}
