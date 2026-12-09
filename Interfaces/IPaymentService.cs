
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface IPaymentService
    {
        Task<List<Payment>> GetByInvoiceAsync(int invoiceId);

        Task<bool> RecordPaymentAsync(PaymentViewModel model);
        Task<Payment?> GetByIdAsync(int paymentId);
    }
}
