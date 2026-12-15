
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface ISaleService
    {
        Task<List<Sale>> GetAllAsync();

        Task<Sale?> GetByIdAsync(int id);

        Task<List<Company>> GetActiveCompaniesAsync();

        Task<List<Branch>> GetBranchesByCompanyAsync(int companyId);

        Task<List<Customer>> GetCustomersByCompanyAsync(int companyId);

        Task<List<Product>> GetProductsByBranchAsync(
            int companyId,
            int branchId);

        Task<bool> CompleteSaleAsync(SaleViewModel model);
    }
}
