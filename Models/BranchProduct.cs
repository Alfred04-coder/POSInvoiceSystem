
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.Models
{
    public class BranchProduct
    {
        public int BranchProductId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int BranchId { get; set; }

        [Required]
        public int ProductId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Company? Company { get; set; }

        public Branch? Branch { get; set; }

        public Product? Product { get; set; }
    }
}
