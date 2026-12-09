
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;
using System.Data;
using System.Security.Claims;

namespace POSInvoiceSystem.Services
{
    public class SaleService : ISaleService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SaleService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<Sale>> GetAllAsync()
        {
            return await _context.Sales
                .Include(s => s.Company)
                .Include(s => s.Branch)
                .Include(s => s.Customer)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
        }

        public async Task<Sale?> GetByIdAsync(int id)
        {
            return await _context.Sales
                .Include(s => s.Company)
                .Include(s => s.Branch)
                .Include(s => s.Customer)
                .Include(s => s.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(s => s.SaleId == id);
        }

        public async Task<List<Company>> GetActiveCompaniesAsync()
        {
            return await _context.Companies
                .Where(c => c.IsActive)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        public async Task<List<Branch>> GetBranchesByCompanyAsync(
            int companyId)
        {
            return await _context.Branches
                .Where(b => b.CompanyId == companyId && b.IsActive)
                .OrderBy(b => b.BranchName)
                .ToListAsync();
        }

        public async Task<List<Customer>> GetCustomersByCompanyAsync(
            int companyId)
        {
            return await _context.Customers
                .Where(c => c.CompanyId == companyId && c.IsActive)
                .OrderBy(c => c.CustomerName)
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductsByCompanyAsync(
            int companyId)
        {
            return await _context.Products
                .Where(p => p.CompanyId == companyId && p.IsActive)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }

        public async Task<bool> CompleteSaleAsync(SaleViewModel model)
        {
            if (model.Items == null ||
                !model.Items.Any() ||
                model.CompanyId <= 0 ||
                model.BranchId <= 0 ||
                model.Discount < 0 ||
                model.TaxAmount < 0)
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
                var company = await _context.Companies
                    .FirstOrDefaultAsync(c =>
                        c.CompanyId == model.CompanyId &&
                        c.IsActive);

                var branch = await _context.Branches
                    .FirstOrDefaultAsync(b =>
                        b.BranchId == model.BranchId &&
                        b.CompanyId == model.CompanyId &&
                        b.IsActive);

                if (company == null || branch == null)
                    return false;

                if (model.CustomerId.HasValue)
                {
                    var customer = await _context.Customers
                        .AnyAsync(c =>
                            c.CustomerId == model.CustomerId.Value &&
                            c.CompanyId == model.CompanyId &&
                            c.IsActive);

                    if (!customer)
                        return false;
                }

                var productIds = model.Items
                    .Select(i => i.ProductId)
                    .Distinct()
                    .ToList();

                var products = await _context.Products
                    .Where(p =>
                        p.CompanyId == model.CompanyId &&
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
                        CompanyId = model.CompanyId,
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

                // Load and validate branch stock.
                var stocks = await _context.ProductStocks
                    .Where(s =>
                        s.CompanyId == model.CompanyId &&
                        s.BranchId == model.BranchId &&
                        productIds.Contains(s.ProductId))
                    .ToListAsync();

                foreach (var group in saleItems.GroupBy(i => i.ProductId))
                {
                    var stock = stocks.FirstOrDefault(s =>
                        s.ProductId == group.Key);

                    int requiredQuantity = (int)group.Sum(i => i.Quantity);

                    if (stock == null ||
                        stock.QuantityInStock < requiredQuantity)
                    {
                        return false;
                    }
                }

                var userId = _httpContextAccessor.HttpContext?
                    .User.FindFirstValue(ClaimTypes.NameIdentifier);

                // Create sale.
                var sale = new Sale
                {
                    CompanyId = model.CompanyId,
                    BranchId = model.BranchId,
                    CustomerId = model.CustomerId,
                    SubTotal = subTotal,
                    Discount = totalDiscount,
                    TaxAmount = model.TaxAmount,
                    TotalAmount = totalAmount,
                    Status = "Completed",
                    SaleDate = DateTime.UtcNow,
                    UserId = userId,
                    Items = saleItems
                };

                _context.Sales.Add(sale);

                await _context.SaveChangesAsync();

                sale.SaleNumber = $"SAL-{sale.SaleId:D6}";

                // Deduct stock and create stock OUT transactions.
                foreach (var group in saleItems.GroupBy(i => i.ProductId))
                {
                    var stock = stocks.First(s =>
                        s.ProductId == group.Key);

                    int quantity = (int)group.Sum(i => i.Quantity);

                    stock.QuantityInStock -= quantity;
                    stock.LastUpdated = DateTime.UtcNow;

                    _context.StockTransactions.Add(
                        new StockTransaction
                        {
                            CompanyId = model.CompanyId,
                            BranchId = model.BranchId,
                            ProductId = group.Key,
                            TransactionType = "OUT",
                            Quantity = quantity,
                            Notes = $"POS Sale: {sale.SaleNumber}",
                            TransactionDate = DateTime.UtcNow,
                            UserId = userId
                        });
                }

                // Automatically generate invoice.
                var invoice = new Invoice
                {
                    CompanyId = model.CompanyId,
                    BranchId = model.BranchId,
                    SaleId = sale.SaleId,
                    InvoiceDate = DateTime.UtcNow,
                    DueDate = DateTime.UtcNow,
                    SubTotal = sale.SubTotal,
                    Discount = model.Discount,
                    TaxAmount = sale.TaxAmount,
                    TotalAmount = sale.TotalAmount,
                    AmountPaid = 0,
                    Balance = sale.TotalAmount,
                    PaymentStatus = "Unpaid",
                    Status = "Issued"
                };

                _context.Invoices.Add(invoice);

                await _context.SaveChangesAsync();

                invoice.InvoiceNumber =
                    $"INV-{invoice.InvoiceId:D6}";

                // Create invoice items.
                foreach (var item in saleItems)
                {
                    _context.InvoiceItems.Add(
                        new InvoiceItem
                        {
                            CompanyId = model.CompanyId,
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
