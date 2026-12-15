using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Interfaces
{
    public interface IBranchDashboardService
    {
        Task<BranchDashboardViewModel?> GetDashboardAsync(
            int companyId,
            int branchId);
    }
}