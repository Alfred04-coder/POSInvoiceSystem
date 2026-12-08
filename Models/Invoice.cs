using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSInvoiceSystem.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int BranchId { get; set; }

        // Null for independent invoices.
        // Populated for invoices generated from POS sales.
        public int? SaleId { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;

        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

        public DateTime? DueDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        // These are maintained from recorded Payment records.
        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountPaid { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; } = 0;

        [StringLength(30)]
        public string PaymentStatus { get; set; } = "Unpaid";

        // New invoices start as drafts.
        [StringLength(30)]
        public string Status { get; set; } = "Draft";

        public Company Company { get; set; } = null!;

        public Branch Branch { get; set; } = null!;

        public Sale? Sale { get; set; }

        public ICollection<InvoiceItem> Items { get; set; }
            = new List<InvoiceItem>();

        public ICollection<Payment> Payments { get; set; }
            = new List<Payment>();
    }
}