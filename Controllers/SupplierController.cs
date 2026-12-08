
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SuppliersController : Controller
    {
        private readonly ISupplierService _supplierService;

        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        public async Task<IActionResult> Index()
        {
            var suppliers = await _supplierService.GetAllAsync();
            return View(suppliers);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCompaniesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupplierViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCompaniesAsync();
                return View(model);
            }

            var result = await _supplierService.CreateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    "", "Unable to register supplier. Please check the selected business.");

                await LoadCompaniesAsync();
                return View(model);
            }

            TempData["Success"] = "Supplier registered successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var supplier = await _supplierService.GetByIdAsync(id);

            if (supplier == null)
                return NotFound();

            var model = new SupplierViewModel
            {
                SupplierId = supplier.SupplierId,
                CompanyId = supplier.CompanyId,
                SupplierName = supplier.SupplierName,
                PhoneNumber = supplier.PhoneNumber,
                Email = supplier.Email,
                Address = supplier.Address,
                IsActive = supplier.IsActive
            };

            await LoadCompaniesAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SupplierViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCompaniesAsync();
                return View(model);
            }

            var result = await _supplierService.UpdateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    "", "Unable to update supplier. Please check your details.");

                await LoadCompaniesAsync();
                return View(model);
            }

            TempData["Success"] = "Supplier updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _supplierService.DeactivateAsync(id);

            TempData[result ? "Success" : "Error"] = result
                ? "Supplier deactivated successfully."
                : "Supplier could not be deactivated.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCompaniesAsync()
        {
            var companies = await _supplierService.GetActiveCompaniesAsync();

            ViewBag.Companies = new SelectList(
                companies,
                "CompanyId",
                "CompanyName");
        }
    }
}
