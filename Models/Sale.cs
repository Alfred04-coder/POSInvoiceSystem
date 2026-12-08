using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSInvoiceSystem.Models
{
    public class Sale
    {
        public int SaleId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int BranchId { get; set; }

        public int? CustomerId { get; set; }

        [StringLength(50)]
        public string? SaleNumber { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [StringLength(30)]
        public string Status { get; set; } = "Completed";

        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        public string? UserId { get; set; }

        public Company Company { get; set; } = null!;

        public Branch Branch { get; set; } = null!;

        public Customer? Customer { get; set; }

        public ICollection<SaleItem> Items { get; set; }
            = new List<SaleItem>();
    }
}