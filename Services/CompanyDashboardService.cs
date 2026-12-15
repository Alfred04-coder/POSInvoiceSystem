
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class CompanyDashboardService : ICompanyDashboardService
    {
        private readonly ApplicationDbContext _context;

        public CompanyDashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CompanyDashboardViewModel?> GetDashboardAsync(
            int companyId,
            int? branchId = null)
        {
            var company = await _context.Companies
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.CompanyId == companyId && c.IsActive);

            if (company == null)
                return null;

            var branchesQuery = _context.Branches
                .AsNoTracking()
                .Where(b =>
                    b.CompanyId == companyId &&
                    b.IsActive);

            var branches = await branchesQuery
                .OrderBy(b => b.BranchName)
                .Select(b => new BranchSummaryViewModel
                {
                    BranchId = b.BranchId,
                    BranchName = b.BranchName,
                    Address = b.Address,
                    PhoneNumber = b.PhoneNumber,
                    IsActive = b.IsActive
                })
                .ToListAsync();

            BranchSummaryViewModel? selectedBranch = null;

            if (branchId.HasValue)
            {
                selectedBranch = branches.FirstOrDefault(
                    b => b.BranchId == branchId.Value);

                // Reject branches that do not belong to this company
                // or are inactive.
                if (selectedBranch == null)
                    return null;
            }

            var salesQuery = _context.Sales
                .AsNoTracking()
                .Where(s =>
                    s.CompanyId == companyId &&
                    s.Status == "Completed");

            var invoicesQuery = _context.Invoices
                .AsNoTracking()
                .Where(i => i.CompanyId == companyId);

            var purchasesQuery = _context.Purchases
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId);

            var expensesQuery = _context.Expenses
                .AsNoTracking()
                .Where(e => e.CompanyId == companyId);

            // Restrict all statistics when a branch is selected.
            if (branchId.HasValue)
            {
                salesQuery = salesQuery.Where(
                    s => s.BranchId == branchId.Value);

                invoicesQuery = invoicesQuery.Where(
                    i => i.BranchId == branchId.Value);

                purchasesQuery = purchasesQuery.Where(
                    p => p.BranchId == branchId.Value);

                expensesQuery = expensesQuery.Where(
                    e => e.BranchId == branchId.Value);
            }

            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var dashboard = new CompanyDashboardViewModel
            {
                CompanyName = company.CompanyName,

                TotalBranches = branches.Count,

                SelectedBranchId = selectedBranch?.BranchId,

                SelectedBranchName = selectedBranch?.BranchName,

                Branches = branches,

                TotalSales = await salesQuery
                    .SumAsync(s => (decimal?)s.TotalAmount) ?? 0,

                TodaySales = await salesQuery
                    .Where(s =>
                        s.SaleDate >= today &&
                        s.SaleDate < tomorrow)
                    .SumAsync(s => (decimal?)s.TotalAmount) ?? 0,

                TotalInvoices = await invoicesQuery
                    .CountAsync(i => i.Status != "Draft"),

                OutstandingInvoiceBalance = await invoicesQuery
                    .Where(i =>
                        i.Status != "Draft" &&
                        i.Balance > 0)
                    .SumAsync(i => (decimal?)i.Balance) ?? 0,

                TotalPurchases = await purchasesQuery.CountAsync(),

                TotalPurchaseAmount = await purchasesQuery
                    .SumAsync(p => (decimal?)p.TotalAmount) ?? 0,

                PendingPurchases = await purchasesQuery
                    .CountAsync(p => !p.IsReceived),

                TotalExpenses = await expensesQuery
                    .SumAsync(e => (decimal?)e.Amount) ?? 0
            };

            return dashboard;
        }
    }
}
