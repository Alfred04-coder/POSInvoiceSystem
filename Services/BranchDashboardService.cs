using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class BranchDashboardService : IBranchDashboardService
    {
        private readonly ApplicationDbContext _context;

        public BranchDashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BranchDashboardViewModel?> GetDashboardAsync(
            int companyId,
            int branchId)
        {
            // Confirm that this branch belongs to the company.
            var branch = await _context.Branches
                .AsNoTracking()
                .Include(b => b.Company)
                .FirstOrDefaultAsync(b =>
                    b.BranchId == branchId &&
                    b.CompanyId == companyId &&
                    b.IsActive &&
                    b.Company.IsActive);

            if (branch == null)
                return null;

            var salesQuery = _context.Sales
                .AsNoTracking()
                .Where(s =>
                    s.CompanyId == companyId &&
                    s.BranchId == branchId &&
                    s.Status == "Completed");

            var invoicesQuery = _context.Invoices
                .AsNoTracking()
                .Where(i =>
                    i.CompanyId == companyId &&
                    i.BranchId == branchId);

            var purchasesQuery = _context.Purchases
                .AsNoTracking()
                .Where(p =>
                    p.CompanyId == companyId &&
                    p.BranchId == branchId);

            var expensesQuery = _context.Expenses
                .AsNoTracking()
                .Where(e =>
                    e.CompanyId == companyId &&
                    e.BranchId == branchId);

            var stockQuery = _context.ProductStocks
                .AsNoTracking()
                .Where(s =>
                    s.CompanyId == companyId &&
                    s.BranchId == branchId);

            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var dashboard = new BranchDashboardViewModel
            {
                CompanyName = branch.Company.CompanyName,
                BranchName = branch.BranchName,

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
                    .SumAsync(e => (decimal?)e.Amount) ?? 0,

                TotalStockProducts = await stockQuery
                    .CountAsync(s => s.QuantityInStock > 0),

                LowStockProducts = await stockQuery
                    .CountAsync(s =>
                        s.QuantityInStock <= s.ReorderLevel),

                TotalQuantityInStock = await stockQuery
                    .SumAsync(s =>
                        (decimal?)s.QuantityInStock) ?? 0
            };

            return dashboard;
        }
    }
}