using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class SaleViewModel
    {
        public int SaleId { get; set; }

        [Required(ErrorMessage = "Please select a business.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Please select a branch.")]
        public int BranchId { get; set; }

        [Display(Name = "Customer")]
        public int? CustomerId { get; set; }

        [Range(typeof(decimal), "0", "999999999",
            ErrorMessage = "Discount cannot be negative.")]
        public decimal Discount { get; set; }

        [Range(typeof(decimal), "0", "999999999",
            ErrorMessage = "Tax cannot be negative.")]
        [Display(Name = "Tax Amount")]
        public decimal TaxAmount { get; set; }

        [Required(ErrorMessage = "Please add at least one product.")]
        [MinLength(1, ErrorMessage = "Please add at least one product.")]
        public List<SaleItemViewModel> Items { get; set; }
            = new List<SaleItemViewModel>();
    }
}