
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PaymentService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<Payment>> GetByInvoiceAsync(int invoiceId)
        {
            return await _context.Payments
                .Where(p => p.InvoiceId == invoiceId)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<bool> RecordPaymentAsync(PaymentViewModel model)
        {
            if (model.Amount <= 0)
                return false;

            if (model.InvoiceId <= 0)
                return false;

            var allowedMethods = new[] { "Cash", "MoMo", "Bank" };

            if (!allowedMethods.Contains(model.PaymentMethod))
                return false;

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            try
            {
                var invoice = await _context.Invoices
                    .FirstOrDefaultAsync(i =>
                        i.InvoiceId == model.InvoiceId);

                if (invoice == null)
                    return false;

                if (invoice.Status != "Issued")
                    return false;

                if (invoice.Balance <= 0)
                    return false;

                if (model.Amount > invoice.Balance)
                    return false;

                invoice.AmountPaid += model.Amount;
                invoice.Balance -= model.Amount;

                if (invoice.Balance == 0)
                {
                    invoice.PaymentStatus = "Paid";
                }
                else
                {
                    invoice.PaymentStatus = "Partially Paid";
                }

                var payment = new Payment
                {
                    CompanyId = invoice.CompanyId,
                    InvoiceId = invoice.InvoiceId,
                    Amount = model.Amount,
                    BalanceAfterPayment = invoice.Balance,
                    PaymentMethod = model.PaymentMethod,
                    Reference = model.Reference,
                    PaymentDate = model.PaymentDate,
                    UserId = _httpContextAccessor.HttpContext?
                        .User?.FindFirst(
                            System.Security.Claims.ClaimTypes.NameIdentifier
                        )?.Value
                };

                _context.Payments.Add(payment);

                await _context.SaveChangesAsync();

                payment.ReceiptNumber =
                    $"PAY-{payment.PaymentId:D6}";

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

        public async Task<Payment?> GetByIdAsync(int paymentId)
        {
            return await _context.Payments
                .Include(p => p.Company)
                .Include(p => p.Invoice)
                    .ThenInclude(i => i.Branch)
                .Include(p => p.Invoice)
                    .ThenInclude(i => i.Sale)
                        .ThenInclude(s => s!.Customer)
                .FirstOrDefaultAsync(p => p.PaymentId == paymentId);
        }
    }
}
