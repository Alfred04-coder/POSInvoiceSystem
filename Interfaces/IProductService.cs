
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();

        Task<List<Product>> GetByCompanyAsync(int companyId);

        Task<Product?> GetByIdAsync(int id);

        Task<List<Company>> GetActiveCompaniesAsync();

        Task<List<Category>> GetCategoriesByCompanyAsync(int companyId);

        Task<bool> CreateAsync(ProductViewModel model);

        Task<bool> UpdateAsync(ProductViewModel model);

        Task<bool> DeactivateAsync(int id);
    }
}
