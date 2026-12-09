using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface IPurchasePaymentService
    {
        Task<List<PurchasePayment>> GetByPurchaseAsync(int purchaseId);

        Task<bool> RecordPaymentAsync(PurchasePaymentViewModel model);
    }
}