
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

  
        [HttpGet]
        public async Task<IActionResult> GetProducts(int branchId)
        {
            var products = await _invoiceService.GetProductsByBranchAsync(branchId);

            return Json(products.Select(p => new
            {
                productId = p.ProductId,
                productName = p.ProductName,
                sku = p.SKU,
                sellingPrice = p.SellingPrice
            }));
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

        // GET: Invoices/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = await _invoiceService.GetCreateViewModelAsync();
            return View(model);
        }

        // POST: Invoices/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InvoiceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadInvoiceDropdownsAsync(model);
                return View(model);
            }

            try
            {
                var result = await _invoiceService.CreateDraftAsync(model);

                if (!result)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "The invoice could not be created. Check the selected customer, products, quantities and discounts.");

                    await LoadInvoiceDropdownsAsync(model);
                    return View(model);
                }

                TempData["Success"] =
                    "Invoice draft created successfully. Stock has not been deducted.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Create));
            }
        }

        // GET: Invoices/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _invoiceService.GetEditViewModelAsync(id);

            if (model == null)
            {
                TempData["Error"] =
                    "Invoice not found or it is not an editable draft.";

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // POST: Invoices/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            InvoiceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadInvoiceDropdownsAsync(model);
                return View(model);
            }

            try
            {
                var result = await _invoiceService.UpdateDraftAsync(id, model);

                if (!result)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "The invoice could not be updated. It may no longer be a draft, or some selected details are invalid.");

                    await LoadInvoiceDropdownsAsync(model);
                    return View(model);
                }

                TempData["Success"] =
                    "Invoice draft updated successfully. Stock was not changed.";

                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Invoices/Issue/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Issue(int id)
        {
            try
            {
                var result = await _invoiceService.IssueInvoiceAsync(id);

                if (!result)
                {
                    TempData["Error"] =
                        "Invoice could not be issued. Check its status and available branch stock.";

                    return RedirectToAction(nameof(Details), new { id });
                }

                TempData["Success"] =
                    "Invoice issued successfully. Stock has been deducted.";

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordPayment(PaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] =
                    "Please enter valid payment details.";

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

            TempData["Success"] =
                "Payment recorded successfully.";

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

        private async Task LoadInvoiceDropdownsAsync(InvoiceViewModel model)
        {
            var dropdowns = await _invoiceService.GetCreateViewModelAsync();

            model.Branches = dropdowns.Branches;
            model.Customers = dropdowns.Customers;

            model.Products = model.BranchId > 0
                ? await _invoiceService.GetProductsByBranchAsync(model.BranchId)
                : new List<POSInvoiceSystem.Models.Product>();
        }



    }
}
