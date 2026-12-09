
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSInvoiceSystem.Models
{
    public class Purchase
    {
        public int PurchaseId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int BranchId { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [StringLength(50)]
        public string? PurchaseNumber { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountPaid { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        [StringLength(30)]
        public string Status { get; set; } = "Pending";
        public bool IsReceived { get; set; } = false;

        public DateTime? ReceivedDate { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;

        public string? UserId { get; set; }

        // Navigation properties
        public Company Company { get; set; } = null!;

        public Branch Branch { get; set; } = null!;

        public Supplier Supplier { get; set; } = null!;

        public ICollection<PurchaseItem> Items { get; set; }
            = new List<PurchaseItem>();
        public ICollection<PurchasePayment> Payments { get; set; }
    = new List<PurchasePayment>();
    }
}
