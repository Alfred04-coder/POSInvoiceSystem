
using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class SaleService : ISaleService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SaleService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        private async Task<ApplicationUser> GetCurrentUserAsync()
        {
            var principal = _httpContextAccessor.HttpContext?.User;

            if (principal == null)
                throw new InvalidOperationException(
                    "User is not authenticated.");

            var user = await _userManager.GetUserAsync(principal);

            if (user == null ||
                !user.IsActive ||
                !user.CompanyId.HasValue)
            {
                throw new InvalidOperationException(
                    "Your user account has no active company assignment.");
            }

            return user;
        }

        private static bool CanAccessBranch(
            ApplicationUser user,
            int companyId,
            int branchId)
        {
            return user.CompanyId == companyId &&
                   (!user.BranchId.HasValue ||
                    user.BranchId.Value == branchId);
        }

        public async Task<List<Sale>> GetAllAsync()
        {
            var user = await GetCurrentUserAsync();

            var query = _context.Sales
                .Where(s =>
                    s.CompanyId == user.CompanyId &&
                    s.BranchId == user.BranchId)
                .Include(s => s.Company)
                .Include(s => s.Branch)
                .Include(s => s.Customer)
                .AsQueryable();

            // Employees can only see their own sales.
            if (await _userManager.IsInRoleAsync(user, "Employee"))
            {
                query = query.Where(s => s.UserId == user.Id);
            }

            return await query
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }

        public async Task<Sale?> GetByIdAsync(int id)
        {
            var user = await GetCurrentUserAsync();

            var query = _context.Sales
                .Where(s =>
                    s.SaleId == id &&
                    s.CompanyId == user.CompanyId &&
                    s.BranchId == user.BranchId)
                .Include(s => s.Company)
                .Include(s => s.Branch)
                .Include(s => s.Customer)
                .Include(s => s.Items)
                    .ThenInclude(i => i.Product)
                .AsQueryable();

            // Employees can only open their own sales.
            if (await _userManager.IsInRoleAsync(user, "Employee"))
            {
                query = query.Where(s => s.UserId == user.Id);
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<Company>> GetActiveCompaniesAsync()
        {
            var user = await GetCurrentUserAsync();

            return await _context.Companies
                .Where(c =>
                    c.CompanyId == user.CompanyId &&
                    c.IsActive)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        public async Task<List<Branch>> GetBranchesByCompanyAsync(
            int companyId)
        {
            var user = await GetCurrentUserAsync();

            if (user.CompanyId != companyId)
                return new List<Branch>();

            var query = _context.Branches
                .Where(b =>
                    b.CompanyId == companyId &&
                    b.IsActive);

            if (user.BranchId.HasValue)
            {
                query = query.Where(b =>
                    b.BranchId == user.BranchId.Value);
            }

            return await query
                .OrderBy(b => b.BranchName)
                .ToListAsync();
        }

        public async Task<List<Customer>> GetCustomersByCompanyAsync(
            int companyId)
        {
            var user = await GetCurrentUserAsync();

            if (user.CompanyId != companyId)
                return new List<Customer>();

            return await _context.Customers
                .Where(c =>
                    c.CompanyId == companyId &&
                    c.IsActive)
                .OrderBy(c => c.CustomerName)
                .ToListAsync();
        }

        // Returns only products assigned to the selected branch.
        public async Task<List<Product>> GetProductsByBranchAsync(
            int companyId,
            int branchId)
        {
            var user = await GetCurrentUserAsync();

            if (!CanAccessBranch(user, companyId, branchId))
                return new List<Product>();

            var branchExists = await _context.Branches.AnyAsync(b =>
                b.CompanyId == companyId &&
                b.BranchId == branchId &&
                b.IsActive);

            if (!branchExists)
                return new List<Product>();

            return await _context.BranchProducts
                .Where(bp =>
                    bp.CompanyId == companyId &&
                    bp.BranchId == branchId &&
                    bp.IsActive &&
                    bp.Product != null &&
                    bp.Product.IsActive)
                .Select(bp => bp.Product!)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }

        public async Task<bool> CompleteSaleAsync(SaleViewModel model)
        {
            var user = await GetCurrentUserAsync();

            int companyId = user.CompanyId!.Value;

            if (model.CompanyId != companyId ||
                model.BranchId <= 0 ||
                model.Items == null ||
                !model.Items.Any() ||
                model.Discount < 0 ||
                model.TaxAmount < 0)
            {
                return false;
            }

            if (user.BranchId.HasValue &&
                model.BranchId != user.BranchId.Value)
            {
                return false;
            }

            if (model.Items.Any(i =>
                i.ProductId <= 0 ||
                i.Quantity <= 0 ||
                i.Discount < 0))
            {
                return false;
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var branch = await _context.Branches
                    .FirstOrDefaultAsync(b =>
                        b.BranchId == model.BranchId &&
                        b.CompanyId == companyId &&
                        b.IsActive);

                if (branch == null)
                    return false;

                if (model.CustomerId.HasValue)
                {
                    var customerExists = await _context.Customers
                        .AnyAsync(c =>
                            c.CustomerId == model.CustomerId.Value &&
                            c.CompanyId == companyId &&
                            c.IsActive);

                    if (!customerExists)
                        return false;
                }

                var productIds = model.Items
                    .Select(i => i.ProductId)
                    .Distinct()
                    .ToList();

                // Validate that every product is assigned to this branch.
                var assignedProductIds = await _context.BranchProducts
                    .Where(bp =>
                        bp.CompanyId == companyId &&
                        bp.BranchId == model.BranchId &&
                        bp.IsActive &&
                        productIds.Contains(bp.ProductId) &&
                        bp.Product != null &&
                        bp.Product.IsActive)
                    .Select(bp => bp.ProductId)
                    .Distinct()
                    .ToListAsync();

                if (assignedProductIds.Count != productIds.Count)
                    return false;

                var products = await _context.Products
                    .Where(p =>
                        p.CompanyId == companyId &&
                        productIds.Contains(p.ProductId) &&
                        p.IsActive)
                    .ToDictionaryAsync(p => p.ProductId);

                if (products.Count != productIds.Count)
                    return false;

                decimal subTotal = 0;
                decimal itemDiscountTotal = 0;

                var saleItems = new List<SaleItem>();

                foreach (var item in model.Items)
                {
                    var product = products[item.ProductId];

                    decimal lineTotal =
                        product.SellingPrice * item.Quantity;

                    if (item.Discount > lineTotal)
                        return false;

                    decimal finalLineTotal =
                        lineTotal - item.Discount;

                    subTotal += lineTotal;
                    itemDiscountTotal += item.Discount;

                    saleItems.Add(new SaleItem
                    {
                        CompanyId = companyId,
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.SellingPrice,
                        UnitCost = product.CostPrice,
                        Discount = item.Discount,
                        TotalAmount = finalLineTotal
                    });
                }

                decimal totalDiscount =
                    itemDiscountTotal + model.Discount;

                if (totalDiscount > subTotal)
                    return false;

                decimal totalAmount =
                    subTotal - totalDiscount + model.TaxAmount;

                if (totalAmount < 0)
                    return false;

                // Load stock belonging to this branch only.
                var stocks = await _context.ProductStocks
                    .Where(s =>
                        s.CompanyId == companyId &&
                        s.BranchId == model.BranchId &&
                        productIds.Contains(s.ProductId))
                    .ToListAsync();

                foreach (var group in saleItems.GroupBy(i => i.ProductId))
                {
                    var stock = stocks.FirstOrDefault(s =>
                        s.ProductId == group.Key);

                    int requiredQuantity =
                        (int)group.Sum(i => i.Quantity);

                    if (stock == null ||
                        stock.QuantityInStock < requiredQuantity)
                    {
                        return false;
                    }
                }

                var now = DateTime.UtcNow;

                // Create sale.
                var sale = new Sale
                {
                    CompanyId = companyId,
                    BranchId = model.BranchId,
                    CustomerId = model.CustomerId,
                    SubTotal = subTotal,
                    Discount = totalDiscount,
                    TaxAmount = model.TaxAmount,
                    TotalAmount = totalAmount,
                    Status = "Completed",
                    SaleDate = now,
                    UserId = user.Id,
                    Items = saleItems
                };

                _context.Sales.Add(sale);

                await _context.SaveChangesAsync();

                sale.SaleNumber = $"SAL-{sale.SaleId:D6}";

                // Deduct stock and create OUT transactions.
                foreach (var group in saleItems.GroupBy(i => i.ProductId))
                {
                    var stock = stocks.First(s =>
                        s.ProductId == group.Key);

                    int quantity = (int)group.Sum(i => i.Quantity);

                    stock.QuantityInStock -= quantity;
                    stock.LastUpdated = now;

                    _context.StockTransactions.Add(
                        new StockTransaction
                        {
                            CompanyId = companyId,
                            BranchId = model.BranchId,
                            ProductId = group.Key,
                            TransactionType = "OUT",
                            Quantity = quantity,
                            Notes = $"POS Sale: {sale.SaleNumber}",
                            TransactionDate = now,
                            UserId = user.Id
                        });
                }

                // Generate the invoice automatically.
                // Do not deduct stock again when this invoice is created.
                var invoice = new Invoice
                {
                    CompanyId = companyId,
                    BranchId = model.BranchId,
                    SaleId = sale.SaleId,
                    InvoiceDate = now,
                    DueDate = now,
                    SubTotal = sale.SubTotal,
                    Discount = totalDiscount,
                    TaxAmount = sale.TaxAmount,
                    TotalAmount = sale.TotalAmount,
                    AmountPaid = 0,
                    Balance = sale.TotalAmount,
                    PaymentStatus = "Unpaid",
                    Status = "Issued",
                    InvoiceNumber = string.Empty
                };

                _context.Invoices.Add(invoice);

                await _context.SaveChangesAsync();

                invoice.InvoiceNumber =
                    $"INV-{invoice.InvoiceId:D6}";

                foreach (var item in saleItems)
                {
                    _context.InvoiceItems.Add(
                        new InvoiceItem
                        {
                            CompanyId = companyId,
                            InvoiceId = invoice.InvoiceId,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            UnitCost = item.UnitCost,
                            Discount = item.Discount,
                            TotalAmount = item.TotalAmount
                        });
                }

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
