
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface IInvoiceService
    {
        Task<List<Invoice>> GetAllAsync();

        Task<Invoice?> GetByIdAsync(int id);

        Task<InvoiceViewModel> GetCreateViewModelAsync();

        Task<InvoiceViewModel?> GetEditViewModelAsync(int id);

        Task<List<Product>> GetProductsByBranchAsync(int branchId);

        Task<bool> CreateDraftAsync(InvoiceViewModel model);

        Task<bool> UpdateDraftAsync(
            int id,
            InvoiceViewModel model);

        Task<bool> IssueInvoiceAsync(int invoiceId);
    }
}
