
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomersController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // Display customers
        public async Task<IActionResult> Index()
        {
            var customers = await _customerService.GetAllAsync();

            return View(customers);
        }

        // Display customer registration form
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCompaniesAsync();

            return View(new CustomerViewModel());
        }

        // Register customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCompaniesAsync();
                return View(model);
            }

            var result = await _customerService.CreateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to register customer. Please check the selected business.");

                await LoadCompaniesAsync();
                return View(model);
            }

            TempData["Success"] = "Customer registered successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Display customer edit form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);

            if (customer == null)
                return NotFound();

            var model = new CustomerViewModel
            {
                CustomerId = customer.CustomerId,
                CompanyId = customer.CompanyId,
                CustomerName = customer.CustomerName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                Address = customer.Address,
                CreditLimit = customer.CreditLimit,
                IsActive = customer.IsActive
            };

            await LoadCompaniesAsync();

            return View(model);
        }

        // Update customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CustomerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCompaniesAsync();
                return View(model);
            }

            var result = await _customerService.UpdateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to update customer.");

                await LoadCompaniesAsync();
                return View(model);
            }

            TempData["Success"] = "Customer updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Deactivate customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _customerService.DeactivateAsync(id);

            if (result)
            {
                TempData["Success"] = "Customer deactivated successfully.";
            }
            else
            {
                TempData["Error"] = "Unable to deactivate customer.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Load businesses for dropdown
        private async Task LoadCompaniesAsync()
        {
            var companies = await _customerService.GetActiveCompaniesAsync();

            ViewBag.Companies = new SelectList(
                companies,
                "CompanyId",
                "CompanyName");
        }
    }
}
