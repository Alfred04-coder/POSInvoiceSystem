using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class ProductStockViewModel
    {
        public int ProductStockId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int BranchId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Range(0, int.MaxValue)]
        [Display(Name = "Quantity in Stock")]
        public int QuantityInStock { get; set; }

        [Range(0, int.MaxValue)]
        [Display(Name = "Reorder Level")]
        public int ReorderLevel { get; set; }
    }
}