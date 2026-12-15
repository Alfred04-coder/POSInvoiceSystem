
using Microsoft.AspNetCore.Identity;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Interfaces
{
    public interface IBranchService
    {
        Task<List<Branch>> GetAllAsync();

        Task<List<Branch>> GetByCompanyAsync(int companyId);

        Task<Branch?> GetByIdAsync(int id);

        Task<bool> CreateAsync(Branch branch);

        Task<IdentityResult> CreateWithManagerAsync(
            Branch branch,
            string managerFullName,
            string managerEmail,
            string managerPassword);

        Task<bool> UpdateAsync(Branch branch);

        Task<bool> DeactivateAsync(int id);
    }
}
