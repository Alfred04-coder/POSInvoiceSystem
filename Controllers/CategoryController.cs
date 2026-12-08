
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync();
            return View(categories);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCompaniesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCompaniesAsync();
                return View(model);
            }

            var result = await _categoryService.CreateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    "", "Unable to create category. It may already exist for this business.");

                await LoadCompaniesAsync();
                return View(model);
            }

            TempData["Success"] = "Category created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            var model = new CategoryViewModel
            {
                CategoryId = category.CategoryId,
                CompanyId = category.CompanyId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive
            };

            await LoadCompaniesAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCompaniesAsync();
                return View(model);
            }

            var result = await _categoryService.UpdateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    "", "Unable to update category. Check for duplicate category names.");

                await LoadCompaniesAsync();
                return View(model);
            }

            TempData["Success"] = "Category updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _categoryService.DeactivateAsync(id);

            TempData[result ? "Success" : "Error"] = result
                ? "Category deactivated successfully."
                : "Category could not be deactivated. It may have products assigned to it.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCompaniesAsync()
        {
            var companies = await _categoryService.GetActiveCompaniesAsync();

            ViewBag.Companies = new SelectList(
                companies,
                "CompanyId",
                "CompanyName");
        }
    }
}
