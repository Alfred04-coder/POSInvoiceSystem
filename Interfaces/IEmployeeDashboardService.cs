using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface IEmployeeDashboardService
    {
        Task<EmployeeDashboardViewModel?> GetDashboardAsync(
            int companyId,
            int branchId,
            string userId);
    }
}