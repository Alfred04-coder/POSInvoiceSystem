
using Microsoft.AspNetCore.Identity;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Interfaces
{
    public interface ICompanyService
    {
        Task<List<Company>> GetAllAsync();

        Task<Company?> GetByIdAsync(int id);

        Task<bool> CreateAsync(Company company);

        Task<IdentityResult> CreateWithAdminAsync(
            Company company,
            string adminFullName,
            string adminEmail,
            string adminPassword);

        Task<bool> UpdateAsync(Company company);

        Task<bool> DeactivateAsync(int id);
    }
}
