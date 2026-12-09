using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class SaleItemViewModel
    {
        [Required(ErrorMessage = "Please select a product.")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid product.")]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "0", "999999999")]
        public decimal Discount { get; set; }
    }
}