
using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Please select a business.")]
        [Display(Name = "Business")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Please select a category.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(150)]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; } = string.Empty;
        [Display(Name = "Product Image")]
        public IFormFile? ImageFile { get; set; }

        public string? ImagePath { get; set; }

        [StringLength(50)]
        public string? SKU { get; set; }

        [StringLength(100)]
        public string? Barcode { get; set; }

        [Range(typeof(decimal), "0.01", "999999999",
            ErrorMessage = "Cost price must be greater than zero.")]
        [Display(Name = "Cost Price")]
        public decimal CostPrice { get; set; }

        [Range(typeof(decimal), "0.01", "999999999",
            ErrorMessage = "Selling price must be greater than zero.")]
        [Display(Name = "Selling Price")]
        public decimal SellingPrice { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
