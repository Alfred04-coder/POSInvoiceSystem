using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface IStockTransactionService
    {
        Task<List<StockTransaction>> GetAllAsync();

        Task<List<StockTransaction>> GetByBranchAsync(int branchId);

        Task<List<Company>> GetActiveCompaniesAsync();

        Task<List<Branch>> GetBranchesByCompanyAsync(int companyId);

        Task<List<Product>> GetProductsByCompanyAsync(int companyId);

        Task<bool> CreateAsync(StockTransactionViewModel model);
    }
}