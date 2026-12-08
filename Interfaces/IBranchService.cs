
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Interfaces
{
    public interface IBranchService
    {
        Task<List<Branch>> GetAllAsync();

        Task<List<Branch>> GetByCompanyAsync(int companyId);

        Task<Branch?> GetByIdAsync(int id);

        Task<bool> CreateAsync(Branch branch);

        Task<bool> UpdateAsync(Branch branch);

        Task<bool> DeactivateAsync(int id);
    }
}
