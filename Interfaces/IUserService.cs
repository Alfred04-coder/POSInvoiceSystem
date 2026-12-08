
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface IUserService
    {
        Task<List<ApplicationUser>> GetAllAsync();

        Task<List<ApplicationUser>> GetStaffAsync();

        Task<ApplicationUser?> GetByIdAsync(string id);

        Task<List<Company>> GetActiveCompaniesAsync();

        Task<List<Branch>> GetBranchesByCompanyAsync(int companyId);

        Task<bool> CreateAsync(UserViewModel model);

        Task<bool> UpdateAsync(UserViewModel model);

        Task<bool> DeactivateAsync(string id);
    }
}
