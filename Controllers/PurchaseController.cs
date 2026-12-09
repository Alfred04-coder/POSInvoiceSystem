
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PurchasesController : Controller
    {
        private readonly IPurchaseService _purchaseService;
        private readonly IPurchasePaymentService _paymentService;

        public PurchasesController(
            IPurchaseService purchaseService,
            IPurchasePaymentService paymentService)
        {
            _purchaseService = purchaseService;
            _paymentService = paymentService;
        }

        public async Task<IActionResult> Index()
        {
            var purchases = await _purchaseService.GetAllAsync();
            return View(purchases);
        }

        public async Task<IActionResult> Details(int id)
        {
            var purchase = await _purchaseService.GetByIdAsync(id);

            if (purchase == null)
                return NotFound();

            ViewBag.Payments =
                await _paymentService.GetByPurchaseAsync(id);

            return View(purchase);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();

            return View(new PurchaseViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            var result = await _purchaseService.CreateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to create purchase. Please check the information entered.");

                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            TempData["Success"] = "Purchase created successfully. Stock will only increase when the purchase is received.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Receive(int id)
        {
            var result = await _purchaseService.ReceivePurchaseAsync(id);

            if (!result)
            {
                TempData["Error"] =
                    "Purchase could not be received. It may already have been received or its details are invalid.";
            }
            else
            {
                TempData["Success"] =
                    "Purchase received successfully. Product stock has been updated.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordPayment(
            PurchasePaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] =
                    "Please enter valid payment details.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = model.PurchaseId });
            }

            var result =
                await _paymentService.RecordPaymentAsync(model);

            if (!result)
            {
                TempData["Error"] =
                    "Payment could not be recorded. Check the purchase status and outstanding balance.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = model.PurchaseId });
            }

            TempData["Success"] =
                "Supplier payment recorded successfully.";

            return RedirectToAction(
                nameof(Details),
                new { id = model.PurchaseId });
        }

        [HttpGet]
        public async Task<IActionResult> GetBranches(int companyId)
        {
            var branches =
                await _purchaseService.GetBranchesByCompanyAsync(companyId);

            return Json(branches.Select(b => new
            {
                branchId = b.BranchId,
                branchName = b.BranchName
            }));
        }

        [HttpGet]
        public async Task<IActionResult> GetSuppliers(int companyId)
        {
            var suppliers =
                await _purchaseService.GetSuppliersByCompanyAsync(companyId);

            return Json(suppliers.Select(s => new
            {
                supplierId = s.SupplierId,
                supplierName = s.SupplierName
            }));
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(int companyId)
        {
            var products =
                await _purchaseService.GetProductsByCompanyAsync(companyId);

            return Json(products.Select(p => new
            {
                productId = p.ProductId,
                productName = p.ProductName,
                costPrice = p.CostPrice
            }));
        }

        private async Task LoadDropdownsAsync(int? companyId = null)
        {
            var companies =
                await _purchaseService.GetActiveCompaniesAsync();

            var products = companyId.HasValue
                ? await _purchaseService.GetProductsByCompanyAsync(companyId.Value)
                : new List<Product>();

            var branches = companyId.HasValue
                ? await _purchaseService.GetBranchesByCompanyAsync(companyId.Value)
                : new List<Branch>();

            var suppliers = companyId.HasValue
                ? await _purchaseService.GetSuppliersByCompanyAsync(companyId.Value)
                : new List<Supplier>();

            ViewBag.Companies = new SelectList(
                companies,
                "CompanyId",
                "CompanyName",
                companyId);

            ViewBag.Branches = new SelectList(
                branches,
                "BranchId",
                "BranchName");

            ViewBag.Suppliers = new SelectList(
                suppliers,
                "SupplierId",
                "SupplierName");

            // Keep this as a Product list, not a SelectList.
            ViewBag.Products = products;
        }
    }
}
