using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class StockTransactionService : IStockTransactionService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public StockTransactionService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<StockTransaction>> GetAllAsync()
        {
            return await _context.StockTransactions
                .AsNoTracking()
                .Include(s => s.Company)
                .Include(s => s.Branch)
                .Include(s => s.Product)
                .OrderByDescending(s => s.TransactionDate)
                .ToListAsync();
        }

        public async Task<List<StockTransaction>> GetByBranchAsync(int branchId)
        {
            return await _context.StockTransactions
                .AsNoTracking()
                .Include(s => s.Company)
                .Include(s => s.Branch)
                .Include(s => s.Product)
                .Where(s => s.BranchId == branchId)
                .OrderByDescending(s => s.TransactionDate)
                .ToListAsync();
        }

        public async Task<List<Company>> GetActiveCompaniesAsync()
        {
            return await _context.Companies
                .Where(c => c.IsActive)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        public async Task<List<Branch>> GetBranchesByCompanyAsync(int companyId)
        {
            return await _context.Branches
                .Where(b => b.CompanyId == companyId && b.IsActive)
                .OrderBy(b => b.BranchName)
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductsByCompanyAsync(int companyId)
        {
            return await _context.Products
                .Where(p => p.CompanyId == companyId && p.IsActive)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }

        public async Task<bool> CreateAsync(StockTransactionViewModel model)
        {
            if (model.Quantity <= 0 ||
                model.Quantity != decimal.Truncate(model.Quantity))
                return false;

            if (model.TransactionType != "IN" &&
                model.TransactionType != "OUT")
                return false;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var stock = await _context.ProductStocks
                    .FirstOrDefaultAsync(s =>
                        s.CompanyId == model.CompanyId &&
                        s.BranchId == model.BranchId &&
                        s.ProductId == model.ProductId);

                if (stock == null)
                    return false;

                if (model.TransactionType == "OUT" &&
                    stock.QuantityInStock < model.Quantity)
                    return false;

                if (model.TransactionType == "IN")
                {
                    stock.QuantityInStock += (int)model.Quantity;
                }
                else
                {
                    stock.QuantityInStock -= (int)model.Quantity;
                }

                stock.LastUpdated = DateTime.UtcNow;

                var userId = _httpContextAccessor.HttpContext?
                    .User.FindFirstValue(ClaimTypes.NameIdentifier);

                var stockTransaction = new StockTransaction
                {
                    CompanyId = model.CompanyId,
                    BranchId = model.BranchId,
                    ProductId = model.ProductId,
                    TransactionType = model.TransactionType,
                    Quantity = model.Quantity,
                    Notes = model.Notes,
                    TransactionDate = DateTime.UtcNow,
                    UserId = userId
                };

                _context.StockTransactions.Add(stockTransaction);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}