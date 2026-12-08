
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSInvoiceSystem.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int InvoiceId { get; set; }

        [Required]
        [StringLength(50)]
        public string ReceiptNumber { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BalanceAfterPayment { get; set; }

        [Required]
        [StringLength(30)]
        public string PaymentMethod { get; set; } = "Cash";

        [StringLength(100)]
        public string? Reference { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public string? UserId { get; set; }

        // Navigation properties
        public Company Company { get; set; } = null!;

        public Invoice Invoice { get; set; } = null!;
    }
}
