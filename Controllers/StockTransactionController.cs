using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StockTransactionsController : Controller
    {
        private readonly IStockTransactionService _stockTransactionService;

        public StockTransactionsController(
            IStockTransactionService stockTransactionService)
        {
            _stockTransactionService = stockTransactionService;
        }

        public async Task<IActionResult> Index()
        {
            var transactions =
                await _stockTransactionService.GetAllAsync();

            return View(transactions);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();

            return View(new StockTransactionViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            StockTransactionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            var result =
                await _stockTransactionService.CreateAsync(model);

            if (!result)
            {
                ModelState.AddModelError("",
                    "Unable to process this stock transaction. Check the stock balance and selected details.");

                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            TempData["Success"] =
                "Stock transaction recorded successfully.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> GetBranches(int companyId)
        {
            var branches =
                await _stockTransactionService
                    .GetBranchesByCompanyAsync(companyId);

            return Json(branches.Select(b => new
            {
                b.BranchId,
                b.BranchName
            }));
        }

        public async Task<IActionResult> GetProducts(int companyId)
        {
            var products =
                await _stockTransactionService
                    .GetProductsByCompanyAsync(companyId);

            return Json(products.Select(p => new
            {
                p.ProductId,
                p.ProductName
            }));
        }

        private async Task LoadDropdownsAsync(int? companyId = null)
        {
            var companies =
                await _stockTransactionService.GetActiveCompaniesAsync();

            ViewBag.Companies = new SelectList(
                companies,
                "CompanyId",
                "CompanyName",
                companyId);

            ViewBag.Branches = new SelectList(
                companyId.HasValue
                    ? await _stockTransactionService
                        .GetBranchesByCompanyAsync(companyId.Value)
                    : new List<POSInvoiceSystem.Models.Branch>(),
                "BranchId",
                "BranchName");

            ViewBag.Products = new SelectList(
                companyId.HasValue
                    ? await _stockTransactionService
                        .GetProductsByCompanyAsync(companyId.Value)
                    : new List<POSInvoiceSystem.Models.Product>(),
                "ProductId",
                "ProductName");
        }
    }
}