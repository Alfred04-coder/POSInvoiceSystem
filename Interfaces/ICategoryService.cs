
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();

        Task<List<Category>> GetByCompanyAsync(int companyId);

        Task<Category?> GetByIdAsync(int id);

        Task<List<Company>> GetActiveCompaniesAsync();

        Task<bool> CreateAsync(CategoryViewModel model);

        Task<bool> UpdateAsync(CategoryViewModel model);

        Task<bool> DeactivateAsync(int id);
    }
}
