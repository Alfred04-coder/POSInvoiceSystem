using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface IProductStockService
    {
        Task<List<ProductStock>> GetAllAsync();

        Task<List<ProductStock>> GetByBranchAsync(int branchId);

        Task<ProductStock?> GetByIdAsync(int id);

        Task<List<Company>> GetActiveCompaniesAsync();

        Task<List<Branch>> GetBranchesByCompanyAsync(int companyId);

        Task<List<Product>> GetProductsByCompanyAsync(int companyId);

        Task<bool> CreateAsync(ProductStockViewModel model);

        Task<bool> UpdateAsync(ProductStockViewModel model);
    }
}