
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class ProductStockService : IProductStockService
    {
        private readonly ApplicationDbContext _context;

        public ProductStockService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductStock>> GetAllAsync()
        {
            return await _context.ProductStocks
                .AsNoTracking()
                .Include(s => s.Company)
                .Include(s => s.Branch)
                .Include(s => s.Product)
                .OrderBy(s => s.Product.ProductName)
                .ToListAsync();
        }

        public async Task<List<ProductStock>> GetByBranchAsync(int branchId)
        {
            return await _context.ProductStocks
                .AsNoTracking()
                .Include(s => s.Company)
                .Include(s => s.Branch)
                .Include(s => s.Product)
                .Where(s => s.BranchId == branchId)
                .OrderBy(s => s.Product.ProductName)
                .ToListAsync();
        }

        public async Task<ProductStock?> GetByIdAsync(int id)
        {
            return await _context.ProductStocks
                .Include(s => s.Company)
                .Include(s => s.Branch)
                .Include(s => s.Product)
                .FirstOrDefaultAsync(s => s.ProductStockId == id);
        }

        public async Task<List<Company>> GetActiveCompaniesAsync()
        {
            return await _context.Companies
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        public async Task<List<Branch>> GetBranchesByCompanyAsync(int companyId)
        {
            return await _context.Branches
                .AsNoTracking()
                .Where(b => b.CompanyId == companyId && b.IsActive)
                .OrderBy(b => b.BranchName)
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductsByCompanyAsync(int companyId)
        {
            return await _context.Products
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && p.IsActive)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }

        public async Task<bool> CreateAsync(ProductStockViewModel model)
        {
            var companyExists = await _context.Companies
                .AnyAsync(c => c.CompanyId == model.CompanyId && c.IsActive);

            if (!companyExists)
                return false;

            var branchExists = await _context.Branches
                .AnyAsync(b =>
                    b.BranchId == model.BranchId &&
                    b.CompanyId == model.CompanyId &&
                    b.IsActive);

            if (!branchExists)
                return false;

            var productExists = await _context.Products
                .AnyAsync(p =>
                    p.ProductId == model.ProductId &&
                    p.CompanyId == model.CompanyId &&
                    p.IsActive);

            if (!productExists)
                return false;

            if (model.QuantityInStock < 0 || model.ReorderLevel < 0)
                return false;

            var stockExists = await _context.ProductStocks
                .AnyAsync(s =>
                    s.CompanyId == model.CompanyId &&
                    s.BranchId == model.BranchId &&
                    s.ProductId == model.ProductId);

            if (stockExists)
                return false;

            var stock = new ProductStock
            {
                CompanyId = model.CompanyId,
                BranchId = model.BranchId,
                ProductId = model.ProductId,
                QuantityInStock = model.QuantityInStock,
                ReorderLevel = model.ReorderLevel,
                LastUpdated = DateTime.UtcNow
            };

            _context.ProductStocks.Add(stock);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(ProductStockViewModel model)
        {
            var stock = await _context.ProductStocks
                .FirstOrDefaultAsync(s =>
                    s.ProductStockId == model.ProductStockId);

            if (stock == null)
                return false;

            // Do not allow moving an existing stock record
            // to another business, branch or product.
            if (stock.CompanyId != model.CompanyId ||
                stock.BranchId != model.BranchId ||
                stock.ProductId != model.ProductId)
                return false;

            if (model.QuantityInStock < 0 || model.ReorderLevel < 0)
                return false;

            stock.ReorderLevel = model.ReorderLevel;
            stock.LastUpdated = DateTime.UtcNow;

            // Quantity changes must be recorded through
            // stock transactions, not ordinary editing.
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
