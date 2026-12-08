
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSInvoiceSystem.Models
{
    public class PurchaseItem
    {
        public int PurchaseItemId { get; set; }

        [Required]
        public int PurchaseId { get; set; }
        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int ProductId { get; set; }

        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCost { get; set; }

        // Navigation properties
        public Purchase Purchase { get; set; } = null!;

        public Product Product { get; set; } = null!;
    }
}
