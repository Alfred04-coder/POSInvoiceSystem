using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class PurchaseItemViewModel
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999",
            ErrorMessage = "Unit cost must be greater than zero.")]
        [Display(Name = "Unit Cost")]
        public decimal UnitCost { get; set; }

        public decimal TotalCost { get; set; }
    }
}