using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class StockTransactionViewModel
    {
        public int StockTransactionId { get; set; }

        [Required]
        [Display(Name = "Business")]
        public int CompanyId { get; set; }

        [Required]
        [Display(Name = "Branch")]
        public int BranchId { get; set; }

        [Required]
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Transaction Type")]
        public string TransactionType { get; set; } = "IN";

        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Quantity { get; set; }

        [StringLength(250)]
        public string? Notes { get; set; }
    }
}