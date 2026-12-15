using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class EmployeeDashboardService : IEmployeeDashboardService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeDashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeDashboardViewModel?> GetDashboardAsync(
            int companyId,
            int branchId,
            string userId)
        {
            // Verify that the employee's branch belongs to their company.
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

            var employee = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.Id == userId &&
                    u.CompanyId == companyId &&
                    u.BranchId == branchId &&
                    u.IsActive);

            if (employee == null)
                return null;

            // Only sales recorded by this employee are included.
            var salesQuery = _context.Sales
                .AsNoTracking()
                .Where(s =>
                    s.CompanyId == companyId &&
                    s.BranchId == branchId &&
                    s.UserId == userId &&
                    s.Status == "Completed");

            // Inventory is visible at branch level.
            var stockQuery = _context.ProductStocks
                .AsNoTracking()
                .Where(s =>
                    s.CompanyId == companyId &&
                    s.BranchId == branchId);

            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var dashboard = new EmployeeDashboardViewModel
            {
                CompanyName = branch.Company.CompanyName,
                BranchName = branch.BranchName,
                EmployeeName = employee.FullName,

                TotalSalesCount = await salesQuery.CountAsync(),

                TodaySalesCount = await salesQuery.CountAsync(s =>
                    s.SaleDate >= today &&
                    s.SaleDate < tomorrow),

                TotalSalesAmount = await salesQuery
                    .SumAsync(s => (decimal?)s.TotalAmount) ?? 0,

                TodaySalesAmount = await salesQuery
                    .Where(s =>
                        s.SaleDate >= today &&
                        s.SaleDate < tomorrow)
                    .SumAsync(s => (decimal?)s.TotalAmount) ?? 0,

                TotalStockProducts = await stockQuery
                    .CountAsync(s => s.QuantityInStock > 0),

                LowStockProducts = await stockQuery
                    .CountAsync(s =>
                        s.QuantityInStock <= s.ReorderLevel),

                TotalQuantityInStock = await stockQuery
                    .SumAsync(s =>
                        (decimal?)s.QuantityInStock) ?? 0,

                RecentSales = await salesQuery
                    .OrderByDescending(s => s.SaleDate)
                    .Take(10)
                    .Select(s => new EmployeeRecentSaleViewModel
                    {
                        SaleId = s.SaleId,
                        SaleNumber = s.SaleNumber,
                        TotalAmount = s.TotalAmount,
                        SaleDate = s.SaleDate,
                        Status = s.Status
                    })
                    .ToListAsync()
            };

            return dashboard;
        }
    }
}