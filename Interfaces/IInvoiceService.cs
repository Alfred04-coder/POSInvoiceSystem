
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface IInvoiceService
    {
        Task<List<Invoice>> GetAllAsync();

        Task<Invoice?> GetByIdAsync(int id);

        Task<InvoiceViewModel> GetCreateViewModelAsync();

        Task<bool> CreateDraftAsync(InvoiceViewModel model);

        Task<bool> IssueInvoiceAsync(int invoiceId);
    }
}
