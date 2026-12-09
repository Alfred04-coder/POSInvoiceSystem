
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductStocksController : Controller
    {
        private readonly IProductStockService _stockService;

        public ProductStocksController(IProductStockService stockService)
        {
            _stockService = stockService;
        }

        public async Task<IActionResult> Index()
        {
            var stocks = await _stockService.GetAllAsync();
            return View(stocks);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();
            return View(new ProductStockViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductStockViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model.CompanyId, model.BranchId, model.ProductId);
                return View(model);
            }

            var result = await _stockService.CreateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(string.Empty,
                    "Unable to create stock. Check your selections or whether stock already exists.");

                await LoadDropdownsAsync(model.CompanyId, model.BranchId, model.ProductId);
                return View(model);
            }

            TempData["Success"] = "Product stock created successfully.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var stock = await _stockService.GetByIdAsync(id);

            if (stock == null)
                return NotFound();

            var model = new ProductStockViewModel
            {
                ProductStockId = stock.ProductStockId,
                CompanyId = stock.CompanyId,
                BranchId = stock.BranchId,
                ProductId = stock.ProductId,
                QuantityInStock = (int)stock.QuantityInStock,
                ReorderLevel = (int)stock.ReorderLevel
            };

            await LoadDropdownsAsync(
                model.CompanyId,
                model.BranchId,
                model.ProductId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductStockViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(
                    model.CompanyId,
                    model.BranchId,
                    model.ProductId);

                return View(model);
            }

            var result = await _stockService.UpdateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(string.Empty,
                    "Unable to update stock information.");

                await LoadDropdownsAsync(
                    model.CompanyId,
                    model.BranchId,
                    model.ProductId);

                return View(model);
            }

            TempData["Success"] = "Stock information updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdownsAsync(
            int? companyId = null,
            int? branchId = null,
            int? productId = null)
        {
            var companies = await _stockService.GetActiveCompaniesAsync();

            ViewBag.Companies = new SelectList(
                companies, "CompanyId", "CompanyName", companyId);

            var branches = companyId.HasValue
                ? await _stockService.GetBranchesByCompanyAsync(companyId.Value)
                : new List<POSInvoiceSystem.Models.Branch>();

            ViewBag.Branches = new SelectList(
                branches, "BranchId", "BranchName", branchId);

            var products = companyId.HasValue
                ? await _stockService.GetProductsByCompanyAsync(companyId.Value)
                : new List<POSInvoiceSystem.Models.Product>();

            ViewBag.Products = new SelectList(
                products, "ProductId", "ProductName", productId);
        }

        [HttpGet]
        public async Task<IActionResult> GetBranches(int companyId)
        {
            var branches = await _stockService.GetBranchesByCompanyAsync(companyId);

            return Json(branches.Select(b => new
            {
                value = b.BranchId,
                text = b.BranchName
            }));
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(int companyId)
        {
            var products = await _stockService.GetProductsByCompanyAsync(companyId);

            return Json(products.Select(p => new
            {
                value = p.ProductId,
                text = p.ProductName
            }));
        }
    }
}
