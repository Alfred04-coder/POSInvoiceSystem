
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            var result = await _productService.CreateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to create product. Check the business, category, prices, SKU and barcode.");

                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            TempData["Success"] = "Product created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            var model = new ProductViewModel
            {
                ProductId = product.ProductId,
                CompanyId = product.CompanyId,
                CategoryId = product.CategoryId,
                ProductName = product.ProductName,
                ImagePath = product.ImagePath,
                SKU = product.SKU,
                Barcode = product.Barcode,
                CostPrice = product.CostPrice,
                SellingPrice = product.SellingPrice,
                IsActive = product.IsActive
            };

            await LoadDropdownsAsync(model.CompanyId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            var result = await _productService.UpdateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to update product. Check the business, category, prices, SKU and barcode.");

                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            TempData["Success"] = "Product updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _productService.DeactivateAsync(id);

            TempData[result ? "Success" : "Error"] = result
                ? "Product deactivated successfully."
                : "Product could not be deactivated.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories(int companyId)
        {
            var categories =
                await _productService.GetCategoriesByCompanyAsync(companyId);

            return Json(categories.Select(c => new
            {
                value = c.CategoryId,
                text = c.CategoryName
            }));
        }

        private async Task LoadDropdownsAsync(
            int? selectedCompanyId = null,
            int? selectedCategoryId = null)
        {
            var companies =
                await _productService.GetActiveCompaniesAsync();

            ViewBag.Companies = new SelectList(
                companies,
                "CompanyId",
                "CompanyName",
                selectedCompanyId);

            var categories = selectedCompanyId.HasValue
                ? await _productService.GetCategoriesByCompanyAsync(
                    selectedCompanyId.Value)
                : new List<POSInvoiceSystem.Models.Category>();

            ViewBag.Categories = new SelectList(
                categories,
                "CategoryId",
                "CategoryName",
                selectedCategoryId);
        }


        [HttpGet]
        public async Task<IActionResult> ManageBranches(int id)
        {
            var model = await _productService
                .GetBranchAssignmentAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageBranches(
            BranchProductAssignmentViewModel model)
        {
            var result = await _productService
                .UpdateBranchAssignmentsAsync(
                    model.ProductId,
                    model.SelectedBranchIds ?? new List<int>());

            if (!result)
            {
                TempData["Error"] =
                    "Unable to update branch assignments. Check the product and selected branches.";

                return RedirectToAction(
                    nameof(ManageBranches),
                    new { id = model.ProductId });
            }

            TempData["Success"] =
                "Product branch assignments updated successfully.";

            return RedirectToAction(nameof(Index));
        }

    }
}
