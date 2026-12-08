
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.Models
{
    public class StockTransaction
    {
        public int StockTransactionId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int BranchId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [StringLength(30)]
        public string TransactionType { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        [StringLength(250)]
        public string? Notes { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public string? UserId { get; set; }

        // Navigation properties
        public Company Company { get; set; } = null!;

        public Branch Branch { get; set; } = null!;

        public Product Product { get; set; } = null!;
    }
}
