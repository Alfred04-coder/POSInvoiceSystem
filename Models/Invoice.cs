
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
        // Optional customer for independent invoices.
        // Null means Walk-in Customer.
        public int? CustomerId { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;

        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

        public DateTime? DueDate { get; set; }

        // Financial summary
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        // Overall invoice discount.
        // Individual item discounts remain in InvoiceItems.
        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        // Maintained from recorded Payment records.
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
        public Customer? Customer { get; set; }

        public ICollection<InvoiceItem> Items { get; set; }
            = new List<InvoiceItem>();

        public ICollection<Payment> Payments { get; set; }
            = new List<Payment>();
    }
}
