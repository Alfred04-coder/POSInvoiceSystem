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
    public class PurchaseService : IPurchaseService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PurchaseService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<Purchase>> GetAllAsync()
        {
            return await _context.Purchases
                .AsNoTracking()
                .Include(p => p.Company)
                .Include(p => p.Branch)
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();
        }

        public async Task<Purchase?> GetByIdAsync(int id)
        {
            return await _context.Purchases
                .AsNoTracking()
                .Include(p => p.Company)
                .Include(p => p.Branch)
                .Include(p => p.Supplier)
                .Include(p => p.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(p => p.PurchaseId == id);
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

        public async Task<List<Supplier>> GetSuppliersByCompanyAsync(int companyId)
        {
            return await _context.Suppliers
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId && s.IsActive)
                .OrderBy(s => s.SupplierName)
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

        public async Task<bool> CreateAsync(PurchaseViewModel model)
        {
            if (model.Items == null || !model.Items.Any())
                return false;

            if (model.AmountPaid < 0)
                return false;

            if (model.Items.Any(i =>
                i.Quantity <= 0 || i.UnitCost <= 0))
                return false;

            var companyExists = await _context.Companies.AnyAsync(c =>
                c.CompanyId == model.CompanyId && c.IsActive);

            var branchExists = await _context.Branches.AnyAsync(b =>
                b.BranchId == model.BranchId &&
                b.CompanyId == model.CompanyId &&
                b.IsActive);

            var supplierExists = await _context.Suppliers.AnyAsync(s =>
                s.SupplierId == model.SupplierId &&
                s.CompanyId == model.CompanyId &&
                s.IsActive);

            if (!companyExists || !branchExists || !supplierExists)
                return false;

            var productIds = model.Items
                .Select(i => i.ProductId)
                .Distinct()
                .ToList();

            var validProductCount = await _context.Products.CountAsync(p =>
                productIds.Contains(p.ProductId) &&
                p.CompanyId == model.CompanyId &&
                p.IsActive);

            if (validProductCount != productIds.Count)
                return false;

            var subTotal = model.Items.Sum(i =>
                i.Quantity * i.UnitCost);

            if (model.AmountPaid > subTotal)
                return false;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var purchase = new Purchase
                {
                    CompanyId = model.CompanyId,
                    BranchId = model.BranchId,
                    SupplierId = model.SupplierId,
                    PurchaseDate = model.PurchaseDate,
                    SubTotal = subTotal,
                    TotalAmount = subTotal,
                    AmountPaid = model.AmountPaid,
                    Balance = subTotal - model.AmountPaid,
                    Status = "Pending",
                    IsReceived = false,
                    ReceivedDate = null,
                    UserId = _httpContextAccessor.HttpContext?
                        .User.FindFirstValue(ClaimTypes.NameIdentifier)
                };

                foreach (var item in model.Items)
                {
                    purchase.Items.Add(new PurchaseItem
                    {
                        CompanyId = model.CompanyId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitCost = item.UnitCost,
                        TotalCost = item.Quantity * item.UnitCost
                    });
                }

                _context.Purchases.Add(purchase);

                await _context.SaveChangesAsync();

                purchase.PurchaseNumber =
                    $"PUR-{purchase.PurchaseId:D6}";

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

        public async Task<bool> ReceivePurchaseAsync(int purchaseId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var purchase = await _context.Purchases
                    .Include(p => p.Items)
                    .FirstOrDefaultAsync(p =>
                        p.PurchaseId == purchaseId);

                if (purchase == null ||
                    purchase.IsReceived ||
                    purchase.Status != "Pending" ||
                    !purchase.Items.Any())
                    return false;

                var userId = _httpContextAccessor.HttpContext?
                    .User.FindFirstValue(ClaimTypes.NameIdentifier);

                // Group items so the same product is updated only once.
                var groupedItems = purchase.Items
                    .GroupBy(i => i.ProductId)
                    .ToList();

                foreach (var group in groupedItems)
                {
                    var totalQuantity = group.Sum(i => i.Quantity);

                    if (totalQuantity <= 0 ||
                        totalQuantity != decimal.Truncate(totalQuantity) ||
                        totalQuantity > int.MaxValue)
                        return false;

                    var stock = await _context.ProductStocks
                        .FirstOrDefaultAsync(s =>
                            s.CompanyId == purchase.CompanyId &&
                            s.BranchId == purchase.BranchId &&
                            s.ProductId == group.Key);

                    if (stock == null)
                    {
                        stock = new ProductStock
                        {
                            CompanyId = purchase.CompanyId,
                            BranchId = purchase.BranchId,
                            ProductId = group.Key,
                            QuantityInStock = (int)totalQuantity,
                            ReorderLevel = 0,
                            LastUpdated = DateTime.UtcNow
                        };

                        _context.ProductStocks.Add(stock);
                    }
                    else
                    {
                        if (stock.QuantityInStock >
                            int.MaxValue - (int)totalQuantity)
                            return false;

                        stock.QuantityInStock += (int)totalQuantity;
                        stock.LastUpdated = DateTime.UtcNow;
                    }

                    // Keep an individual transaction for each purchase line.
                    foreach (var item in group)
                    {
                        _context.StockTransactions.Add(
                            new StockTransaction
                            {
                                CompanyId = purchase.CompanyId,
                                BranchId = purchase.BranchId,
                                ProductId = item.ProductId,
                                TransactionType = "IN",
                                Quantity = item.Quantity,
                                Notes = $"Purchase received: {purchase.PurchaseNumber}",
                                TransactionDate = DateTime.UtcNow,
                                UserId = userId
                            });
                    }
                }

                purchase.IsReceived = true;
                purchase.ReceivedDate = DateTime.UtcNow;
                purchase.Status = "Received";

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