
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllAsync();

        Task<List<Customer>> GetByCompanyAsync(int companyId);

        Task<Customer?> GetByIdAsync(int id);

        Task<List<Company>> GetActiveCompaniesAsync();

        Task<bool> CreateAsync(CustomerViewModel model);

        Task<bool> UpdateAsync(CustomerViewModel model);

        Task<bool> DeactivateAsync(int id);
    }
}
