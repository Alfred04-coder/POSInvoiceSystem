
using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public InvoiceService(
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

        private async Task<bool> BranchExistsAsync(
            int companyId,
            int branchId)
        {
            return await _context.Branches.AnyAsync(b =>
                b.CompanyId == companyId &&
                b.BranchId == branchId &&
                b.IsActive);
        }

        // Gets products assigned to a particular branch.
        private async Task<List<Product>> GetAssignedProductsAsync(
            int companyId,
            int branchId)
        {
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

        // Validates every product against the selected branch.
        private async Task<bool> ProductsAssignedToBranchAsync(
            int companyId,
            int branchId,
            List<int> productIds)
        {
            if (productIds == null || !productIds.Any())
                return false;

            var distinctIds = productIds.Distinct().ToList();

            var assignedIds = await _context.BranchProducts
                .Where(bp =>
                    bp.CompanyId == companyId &&
                    bp.BranchId == branchId &&
                    bp.IsActive &&
                    distinctIds.Contains(bp.ProductId) &&
                    bp.Product != null &&
                    bp.Product.IsActive)
                .Select(bp => bp.ProductId)
                .Distinct()
                .ToListAsync();

            return assignedIds.Count == distinctIds.Count;
        }

        public async Task<List<Invoice>> GetAllAsync()
        {
            var user = await GetCurrentUserAsync();

            var query = _context.Invoices
                .Where(i => i.CompanyId == user.CompanyId)
                .Include(i => i.Company)
                .Include(i => i.Branch)
                .Include(i => i.Customer)
                .Include(i => i.Sale)
                    .ThenInclude(s => s!.Customer)
                .AsQueryable();

            if (user.BranchId.HasValue)
            {
                query = query.Where(i =>
                    i.BranchId == user.BranchId.Value);
            }

            return await query
                .OrderByDescending(i => i.InvoiceDate)
                .ToListAsync();
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            var user = await GetCurrentUserAsync();

            var query = _context.Invoices
                .Where(i =>
                    i.InvoiceId == id &&
                    i.CompanyId == user.CompanyId)
                .Include(i => i.Company)
                .Include(i => i.Branch)
                .Include(i => i.Customer)
                .Include(i => i.Sale)
                    .ThenInclude(s => s!.Customer)
                .Include(i => i.Items)
                    .ThenInclude(item => item.Product)
                .Include(i => i.Payments)
                .AsQueryable();

            if (user.BranchId.HasValue)
            {
                query = query.Where(i =>
                    i.BranchId == user.BranchId.Value);
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<InvoiceViewModel> GetCreateViewModelAsync()
        {
            var user = await GetCurrentUserAsync();
            int companyId = user.CompanyId!.Value;

            var branchesQuery = _context.Branches
                .Where(b =>
                    b.CompanyId == companyId &&
                    b.IsActive);

            if (user.BranchId.HasValue)
            {
                branchesQuery = branchesQuery.Where(b =>
                    b.BranchId == user.BranchId.Value);
            }

            var branches = await branchesQuery
                .OrderBy(b => b.BranchName)
                .ToListAsync();

            int branchId = user.BranchId ??
                           branches.FirstOrDefault()?.BranchId ?? 0;

            return new InvoiceViewModel
            {
                CompanyId = companyId,
                BranchId = branchId,

                Branches = branches,

                Customers = await _context.Customers
                    .Where(c =>
                        c.CompanyId == companyId &&
                        c.IsActive)
                    .OrderBy(c => c.CustomerName)
                    .ToListAsync(),

                Products = branchId > 0
                    ? await GetAssignedProductsAsync(
                        companyId,
                        branchId)
                    : new List<Product>()
            };
        }

        // Used by the invoice form when its branch selection changes.
        public async Task<List<Product>> GetProductsByBranchAsync(
            int branchId)
        {
            var user = await GetCurrentUserAsync();
            int companyId = user.CompanyId!.Value;

            if (!CanAccessBranch(user, companyId, branchId))
                return new List<Product>();

            if (!await BranchExistsAsync(companyId, branchId))
                return new List<Product>();

            return await GetAssignedProductsAsync(
                companyId,
                branchId);
        }

        public async Task<InvoiceViewModel?> GetEditViewModelAsync(
            int id)
        {
            var user = await GetCurrentUserAsync();
            int companyId = user.CompanyId!.Value;

            var query = _context.Invoices
                .AsNoTracking()
                .Where(i =>
                    i.InvoiceId == id &&
                    i.CompanyId == companyId &&
                    i.Status == "Draft" &&
                    i.SaleId == null)
                .Include(i => i.Items)
                .AsQueryable();

            if (user.BranchId.HasValue)
            {
                query = query.Where(i =>
                    i.BranchId == user.BranchId.Value);
            }

            var invoice = await query.FirstOrDefaultAsync();

            if (invoice == null)
                return null;

            var branchesQuery = _context.Branches
                .Where(b =>
                    b.CompanyId == companyId &&
                    b.IsActive);

            if (user.BranchId.HasValue)
            {
                branchesQuery = branchesQuery.Where(b =>
                    b.BranchId == user.BranchId.Value);
            }

            var branches = await branchesQuery
                .OrderBy(b => b.BranchName)
                .ToListAsync();

            return new InvoiceViewModel
            {
                CompanyId = companyId,
                BranchId = invoice.BranchId,
                CustomerId = invoice.CustomerId,
                InvoiceDate = invoice.InvoiceDate,
                DueDate = invoice.DueDate,
                Discount = invoice.Discount,
                TaxAmount = invoice.TaxAmount,

                Items = invoice.Items.Select(item =>
                    new InvoiceItemViewModel
                    {
                        ProductId = item.ProductId,
                        Quantity = (int)item.Quantity,
                        Discount = item.Discount
                    }).ToList(),

                Branches = branches,

                Customers = await _context.Customers
                    .Where(c =>
                        c.CompanyId == companyId &&
                        c.IsActive)
                    .OrderBy(c => c.CustomerName)
                    .ToListAsync(),

                Products = await GetAssignedProductsAsync(
                    companyId,
                    invoice.BranchId)
            };
        }

        public async Task<bool> CreateDraftAsync(
            InvoiceViewModel model)
        {
            var user = await GetCurrentUserAsync();
            int companyId = user.CompanyId!.Value;

            if (model.Items == null ||
                !model.Items.Any() ||
                model.Discount < 0 ||
                model.TaxAmount < 0)
            {
                return false;
            }

            if (!CanAccessBranch(
                user,
                companyId,
                model.BranchId))
            {
                return false;
            }

            if (model.DueDate.HasValue &&
                model.DueDate.Value.Date < model.InvoiceDate.Date)
            {
                return false;
            }

            if (model.Items.Any(item =>
                item.ProductId <= 0 ||
                item.Quantity <= 0 ||
                item.Discount < 0))
            {
                return false;
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                if (!await BranchExistsAsync(
                    companyId,
                    model.BranchId))
                {
                    return false;
                }

                if (model.CustomerId.HasValue)
                {
                    var customerExists =
                        await _context.Customers.AnyAsync(c =>
                            c.CompanyId == companyId &&
                            c.CustomerId == model.CustomerId.Value &&
                            c.IsActive);

                    if (!customerExists)
                        return false;
                }

                var productIds = model.Items
                    .Select(i => i.ProductId)
                    .Distinct()
                    .ToList();

                if (!await ProductsAssignedToBranchAsync(
                    companyId,
                    model.BranchId,
                    productIds))
                {
                    return false;
                }

                var products = await _context.Products
                    .Where(p =>
                        p.CompanyId == companyId &&
                        p.IsActive &&
                        productIds.Contains(p.ProductId))
                    .ToDictionaryAsync(p => p.ProductId);

                if (products.Count != productIds.Count)
                    return false;

                decimal subTotal = 0;
                decimal itemDiscountTotal = 0;

                var invoice = new Invoice
                {
                    CompanyId = companyId,
                    BranchId = model.BranchId,
                    CustomerId = model.CustomerId,
                    InvoiceDate = model.InvoiceDate,
                    DueDate = model.DueDate,
                    Discount = model.Discount,
                    TaxAmount = model.TaxAmount,
                    AmountPaid = 0,
                    Balance = 0,
                    PaymentStatus = "Unpaid",
                    Status = "Draft",
                    InvoiceNumber = string.Empty
                };

                foreach (var item in model.Items)
                {
                    var product = products[item.ProductId];

                    decimal lineGross =
                        product.SellingPrice * item.Quantity;

                    if (item.Discount > lineGross)
                        return false;

                    decimal lineTotal =
                        lineGross - item.Discount;

                    subTotal += lineGross;
                    itemDiscountTotal += item.Discount;

                    invoice.Items.Add(new InvoiceItem
                    {
                        CompanyId = companyId,
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.SellingPrice,
                        UnitCost = product.CostPrice,
                        Discount = item.Discount,
                        TotalAmount = lineTotal
                    });
                }

                if (model.Discount >
                    subTotal - itemDiscountTotal)
                {
                    return false;
                }

                decimal totalAmount =
                    subTotal -
                    itemDiscountTotal -
                    model.Discount +
                    model.TaxAmount;

                if (totalAmount < 0)
                    return false;

                invoice.SubTotal = subTotal;
                invoice.TotalAmount = totalAmount;
                invoice.Balance = totalAmount;

                _context.Invoices.Add(invoice);

                await _context.SaveChangesAsync();

                invoice.InvoiceNumber =
                    $"INV-{invoice.InvoiceId:D6}";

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

        public async Task<bool> UpdateDraftAsync(
            int id,
            InvoiceViewModel model)
        {
            var user = await GetCurrentUserAsync();
            int companyId = user.CompanyId!.Value;

            if (model.Items == null ||
                !model.Items.Any() ||
                model.Discount < 0 ||
                model.TaxAmount < 0)
            {
                return false;
            }

            if (!CanAccessBranch(
                user,
                companyId,
                model.BranchId))
            {
                return false;
            }

            if (model.DueDate.HasValue &&
                model.DueDate.Value.Date < model.InvoiceDate.Date)
            {
                return false;
            }

            if (model.Items.Any(item =>
                item.ProductId <= 0 ||
                item.Quantity <= 0 ||
                item.Discount < 0))
            {
                return false;
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var invoiceQuery = _context.Invoices
                    .Include(i => i.Items)
                    .Where(i =>
                        i.InvoiceId == id &&
                        i.CompanyId == companyId &&
                        i.Status == "Draft" &&
                        i.SaleId == null);

                if (user.BranchId.HasValue)
                {
                    invoiceQuery = invoiceQuery.Where(i =>
                        i.BranchId == user.BranchId.Value);
                }

                var invoice = await invoiceQuery.FirstOrDefaultAsync();

                if (invoice == null)
                    return false;

                if (!await BranchExistsAsync(
                    companyId,
                    model.BranchId))
                {
                    return false;
                }

                if (model.CustomerId.HasValue)
                {
                    var customerExists =
                        await _context.Customers.AnyAsync(c =>
                            c.CompanyId == companyId &&
                            c.CustomerId == model.CustomerId.Value &&
                            c.IsActive);

                    if (!customerExists)
                        return false;
                }

                var productIds = model.Items
                    .Select(i => i.ProductId)
                    .Distinct()
                    .ToList();

                if (!await ProductsAssignedToBranchAsync(
                    companyId,
                    model.BranchId,
                    productIds))
                {
                    return false;
                }

                var products = await _context.Products
                    .Where(p =>
                        p.CompanyId == companyId &&
                        p.IsActive &&
                        productIds.Contains(p.ProductId))
                    .ToDictionaryAsync(p => p.ProductId);

                if (products.Count != productIds.Count)
                    return false;

                decimal subTotal = 0;
                decimal itemDiscountTotal = 0;

                var updatedItems = new List<InvoiceItem>();

                foreach (var item in model.Items)
                {
                    var product = products[item.ProductId];

                    decimal lineGross =
                        product.SellingPrice * item.Quantity;

                    if (item.Discount > lineGross)
                        return false;

                    decimal lineTotal =
                        lineGross - item.Discount;

                    subTotal += lineGross;
                    itemDiscountTotal += item.Discount;

                    updatedItems.Add(new InvoiceItem
                    {
                        CompanyId = companyId,
                        InvoiceId = invoice.InvoiceId,
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.SellingPrice,
                        UnitCost = product.CostPrice,
                        Discount = item.Discount,
                        TotalAmount = lineTotal
                    });
                }

                if (model.Discount >
                    subTotal - itemDiscountTotal)
                {
                    return false;
                }

                decimal totalAmount =
                    subTotal -
                    itemDiscountTotal -
                    model.Discount +
                    model.TaxAmount;

                if (totalAmount < 0)
                    return false;

                // Replace invoice items without changing stock.
                _context.InvoiceItems.RemoveRange(invoice.Items);
                invoice.Items.Clear();

                foreach (var item in updatedItems)
                {
                    invoice.Items.Add(item);
                }

                invoice.BranchId = model.BranchId;
                invoice.CustomerId = model.CustomerId;
                invoice.InvoiceDate = model.InvoiceDate;
                invoice.DueDate = model.DueDate;
                invoice.SubTotal = subTotal;
                invoice.Discount = model.Discount;
                invoice.TaxAmount = model.TaxAmount;
                invoice.TotalAmount = totalAmount;
                invoice.Balance = totalAmount - invoice.AmountPaid;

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

        public async Task<bool> IssueInvoiceAsync(int invoiceId)
        {
            var user = await GetCurrentUserAsync();
            int companyId = user.CompanyId!.Value;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var invoice = await _context.Invoices
                    .Include(i => i.Items)
                    .FirstOrDefaultAsync(i =>
                        i.InvoiceId == invoiceId &&
                        i.CompanyId == companyId);

                if (invoice == null ||
                    invoice.SaleId.HasValue ||
                    invoice.Status != "Draft" ||
                    !invoice.Items.Any())
                {
                    return false;
                }

                if (!CanAccessBranch(
                    user,
                    companyId,
                    invoice.BranchId))
                {
                    return false;
                }

                if (!await BranchExistsAsync(
                    companyId,
                    invoice.BranchId))
                {
                    return false;
                }

                var groupedItems = invoice.Items
                    .GroupBy(i => i.ProductId)
                    .Select(g => new
                    {
                        ProductId = g.Key,
                        Quantity = g.Sum(i => i.Quantity)
                    })
                    .ToList();

                if (!await ProductsAssignedToBranchAsync(
                    companyId,
                    invoice.BranchId,
                    groupedItems.Select(i => i.ProductId).ToList()))
                {
                    return false;
                }

                var stocks = new List<(
                    ProductStock Stock,
                    decimal Quantity)>();

                foreach (var item in groupedItems)
                {
                    if (item.Quantity <= 0 ||
                        item.Quantity != decimal.Truncate(
                            item.Quantity))
                    {
                        return false;
                    }

                    var stock = await _context.ProductStocks
                        .FirstOrDefaultAsync(s =>
                            s.CompanyId == companyId &&
                            s.BranchId == invoice.BranchId &&
                            s.ProductId == item.ProductId);

                    if (stock == null ||
                        stock.QuantityInStock < item.Quantity)
                    {
                        return false;
                    }

                    stocks.Add((stock, item.Quantity));
                }

                foreach (var entry in stocks)
                {
                    entry.Stock.QuantityInStock -= entry.Quantity;
                    entry.Stock.LastUpdated = DateTime.UtcNow;

                    _context.StockTransactions.Add(
                        new StockTransaction
                        {
                            CompanyId = companyId,
                            BranchId = invoice.BranchId,
                            ProductId = entry.Stock.ProductId,
                            TransactionType = "OUT",
                            Quantity = entry.Quantity,
                            Notes = $"Issued against invoice {invoice.InvoiceNumber}",
                            TransactionDate = DateTime.UtcNow,
                            UserId = user.Id
                        });
                }

                invoice.Status = "Issued";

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
