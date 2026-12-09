using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;
using System.Data;
using System.Security.Claims;

namespace POSInvoiceSystem.Services
{
    public class PurchasePaymentService : IPurchasePaymentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PurchasePaymentService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<PurchasePayment>> GetByPurchaseAsync(int purchaseId)
        {
            return await _context.PurchasePayments
                .Include(p => p.Purchase)
                .Where(p => p.PurchaseId == purchaseId)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<bool> RecordPaymentAsync(PurchasePaymentViewModel model)
        {
            if (model.Amount <= 0 ||
                model.PurchaseId <= 0 ||
                !new[] { "Cash", "MoMo", "Bank" }.Contains(model.PaymentMethod))
            {
                return false;
            }

            using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

            var purchase = await _context.Purchases
                .FirstOrDefaultAsync(p => p.PurchaseId == model.PurchaseId);

            if (purchase == null || purchase.Status != "Received")
                return false;

            if (model.Amount > purchase.Balance)
                return false;

            var payment = new PurchasePayment
            {
                CompanyId = purchase.CompanyId,
                PurchaseId = purchase.PurchaseId,
                Amount = model.Amount,
                PaymentMethod = model.PaymentMethod,
                Reference = model.Reference,
                PaymentDate = DateTime.UtcNow,
                UserId = _httpContextAccessor.HttpContext?
                    .User.FindFirstValue(ClaimTypes.NameIdentifier)
            };

            _context.PurchasePayments.Add(payment);

            purchase.AmountPaid += model.Amount;
            purchase.Balance -= model.Amount;

            purchase.Status = purchase.Balance == 0
                ? "Paid"
                : "Received";

            await _context.SaveChangesAsync();

            payment.ReceiptNumber =
                $"SPAY-{payment.PurchasePaymentId:D6}";

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }
    }
}