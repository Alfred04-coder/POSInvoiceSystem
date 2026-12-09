
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class InvoicesController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IPaymentService _paymentService;

        public InvoicesController(
            IInvoiceService invoiceService,
            IPaymentService paymentService)
        {
            _invoiceService = invoiceService;
            _paymentService = paymentService;
        }

        public async Task<IActionResult> Index()
        {
            var invoices = await _invoiceService.GetAllAsync();
            return View(invoices);
        }

        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);

            if (invoice == null)
                return NotFound();

            ViewBag.Payments =
                await _paymentService.GetByInvoiceAsync(id);

            return View(invoice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordPayment(PaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please enter valid payment details.";
                return RedirectToAction(
                    nameof(Details),
                    new { id = model.InvoiceId });
            }

            var result =
                await _paymentService.RecordPaymentAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Payment could not be recorded. Check the invoice balance and payment details.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = model.InvoiceId });
            }

            TempData["Success"] = "Payment recorded successfully.";

            return RedirectToAction(
                nameof(Details),
                new { id = model.InvoiceId });
        }

        public async Task<IActionResult> Receipt(int id)
        {
            var payment = await _paymentService.GetByIdAsync(id);

            if (payment == null)
                return NotFound();

            return View(payment);
        }
    }
}
