using System.ComponentModel.DataAnnotations;

namespace POSInvoiceSystem.ViewModels
{
    public class PurchasePaymentViewModel
    {
        public int PurchaseId { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(30)]
        public string PaymentMethod { get; set; } = "Cash";

        [StringLength(100)]
        public string? Reference { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Today;
    }
}