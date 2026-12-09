using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface IPurchaseService
    {
        Task<List<Purchase>> GetAllAsync();

        Task<Purchase?> GetByIdAsync(int id);

        Task<List<Company>> GetActiveCompaniesAsync();

        Task<List<Branch>> GetBranchesByCompanyAsync(int companyId);

        Task<List<Supplier>> GetSuppliersByCompanyAsync(int companyId);

        Task<List<Product>> GetProductsByCompanyAsync(int companyId);

        Task<bool> CreateAsync(PurchaseViewModel model);

        Task<bool> ReceivePurchaseAsync(int purchaseId);
    }
}