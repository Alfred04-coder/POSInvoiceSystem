
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface ISupplierService
    {
        Task<List<Supplier>> GetAllAsync();

        Task<List<Supplier>> GetByCompanyAsync(int companyId);

        Task<Supplier?> GetByIdAsync(int id);

        Task<List<Company>> GetActiveCompaniesAsync();

        Task<bool> CreateAsync(SupplierViewModel model);

        Task<bool> UpdateAsync(SupplierViewModel model);

        Task<bool> DeactivateAsync(int id);
    }
}
