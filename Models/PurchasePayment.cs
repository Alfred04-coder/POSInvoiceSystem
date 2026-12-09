using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSInvoiceSystem.Models
{
    public class PurchasePayment
    {
        public int PurchasePaymentId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int PurchaseId { get; set; }

        [Required]
        [StringLength(50)]
        public string ReceiptNumber { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(30)]
        public string PaymentMethod { get; set; } = "Cash";

        [StringLength(100)]
        public string? Reference { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [StringLength(450)]
        public string? UserId { get; set; }

        public Company Company { get; set; } = null!;

        public Purchase Purchase { get; set; } = null!;
    }
}