using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class PurchaseViewModel
    {
        public int PurchaseId { get; set; }

        [Required(ErrorMessage = "Please select a business.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Please select a branch.")]
        public int BranchId { get; set; }

        [Required(ErrorMessage = "Please select a supplier.")]
        public int SupplierId { get; set; }

        [Required]
        public DateTime PurchaseDate { get; set; } = DateTime.Today;

        [Range(typeof(decimal), "0", "999999999")]
        [Display(Name = "Amount Paid")]
        public decimal AmountPaid { get; set; }

        public List<PurchaseItemViewModel> Items { get; set; }
            = new List<PurchaseItemViewModel>();
    }
}