
using System.Data;
using System.Security.Claims;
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
                throw new InvalidOperationException("User is not authenticated.");

            var user = await _userManager.GetUserAsync(principal);

            if (user == null || !user.IsActive || !user.CompanyId.HasValue)
                throw new InvalidOperationException("Your user account has no active company assignment.");

            return user;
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
                    .ThenInclude(s => s!.Customer);

            if (user.BranchId.HasValue)
                query = query.Where(i => i.BranchId == user.BranchId.Value)
                    .Include(i => i.Company)
                    .Include(i => i.Branch)
                    .Include(i => i.Customer)
                    .Include(i => i.Sale)
                        .ThenInclude(s => s!.Customer);

            return await query
                .OrderByDescending(i => i.InvoiceDate)
                .ToListAsync();
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            var user = await GetCurrentUserAsync();

            var query = _context.Invoices
                .Where(i => i.InvoiceId == id &&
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
                query = query.Where(i => i.BranchId == user.BranchId.Value);

            return await query.FirstOrDefaultAsync();
        }

        public async Task<InvoiceViewModel> GetCreateViewModelAsync()
        {
            var user = await GetCurrentUserAsync();
            var companyId = user.CompanyId!.Value;

            var branchesQuery = _context.Branches
                .Where(b => b.CompanyId == companyId && b.IsActive);

            if (user.BranchId.HasValue)
                branchesQuery = branchesQuery
                    .Where(b => b.BranchId == user.BranchId.Value);

            var branches = await branchesQuery
                .OrderBy(b => b.BranchName)
                .ToListAsync();

            return new InvoiceViewModel
            {
                CompanyId = companyId,
                BranchId = user.BranchId ?? branches.FirstOrDefault()?.BranchId ?? 0,
                Branches = branches,

                Customers = await _context.Customers
                    .Where(c => c.CompanyId == companyId && c.IsActive)
                    .OrderBy(c => c.CustomerName)
                    .ToListAsync(),

                Products = await _context.Products
                    .Where(p => p.CompanyId == companyId && p.IsActive)
                    .OrderBy(p => p.ProductName)
                    .ToListAsync()
            };
        }

        public async Task<bool> CreateDraftAsync(InvoiceViewModel model)
        {
            var user = await GetCurrentUserAsync();
            var companyId = user.CompanyId!.Value;

            if (model.Items == null || !model.Items.Any())
                return false;

            if (model.Discount < 0 || model.TaxAmount < 0)
                return false;

            if (user.BranchId.HasValue &&
                model.BranchId != user.BranchId.Value)
                return false;

            var branchExists = await _context.Branches.AnyAsync(b =>
                b.CompanyId == companyId &&
                b.BranchId == model.BranchId &&
                b.IsActive);

            if (!branchExists)
                return false;

            if (model.CustomerId.HasValue)
            {
                var customerExists = await _context.Customers.AnyAsync(c =>
                    c.CompanyId == companyId &&
                    c.CustomerId == model.CustomerId.Value &&
                    c.IsActive);

                if (!customerExists)
                    return false;
            }

            if (model.DueDate.HasValue &&
                model.DueDate.Value.Date < model.InvoiceDate.Date)
                return false;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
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

                decimal subTotal = 0;
                decimal itemDiscountTotal = 0;

                foreach (var item in model.Items)
                {
                    if (item.ProductId <= 0 ||
                        item.Quantity <= 0 ||
                        item.Discount < 0)
                        return false;

                    var product = await _context.Products
                        .FirstOrDefaultAsync(p =>
                            p.CompanyId == companyId &&
                            p.ProductId == item.ProductId &&
                            p.IsActive);

                    if (product == null)
                        return false;

                    decimal lineGross =
                        product.SellingPrice * item.Quantity;

                    if (item.Discount > lineGross)
                        return false;

                    decimal lineTotal = lineGross - item.Discount;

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

                if (model.Discount > subTotal - itemDiscountTotal)
                    return false;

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

        public async Task<bool> IssueInvoiceAsync(int invoiceId)
        {
            var user = await GetCurrentUserAsync();
            var companyId = user.CompanyId!.Value;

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
                    return false;

                if (user.BranchId.HasValue &&
                    invoice.BranchId != user.BranchId.Value)
                    return false;

                var groupedItems = invoice.Items
                    .GroupBy(i => i.ProductId)
                    .Select(g => new
                    {
                        ProductId = g.Key,
                        Quantity = g.Sum(i => i.Quantity)
                    })
                    .ToList();

                var stocks = new List<(ProductStock Stock, decimal Quantity)>();

                foreach (var item in groupedItems)
                {
                    if (item.Quantity <= 0 ||
                        item.Quantity != decimal.Truncate(item.Quantity))
                        return false;

                    var stock = await _context.ProductStocks
                        .FirstOrDefaultAsync(s =>
                            s.CompanyId == companyId &&
                            s.BranchId == invoice.BranchId &&
                            s.ProductId == item.ProductId);

                    if (stock == null ||
                        stock.QuantityInStock < item.Quantity)
                        return false;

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
