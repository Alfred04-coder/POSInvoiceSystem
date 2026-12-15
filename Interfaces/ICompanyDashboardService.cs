
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface ICompanyDashboardService
    {
        Task<CompanyDashboardViewModel?> GetDashboardAsync(
            int companyId,
            int? branchId = null);
    }
}
