
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BusinessesController : Controller
    {
        private readonly ICompanyService _companyService;

        public BusinessesController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        public async Task<IActionResult> Index()
        {
            var companies = await _companyService.GetAllAsync();

            return View(companies);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CompanyViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CompanyViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var company = new Company
            {
                CompanyName = model.CompanyName,
                BusinessType = model.BusinessType,
                RegistrationNumber = model.RegistrationNumber,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                Address = model.Address,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _companyService.CreateAsync(company);

            TempData["Success"] = "Business registered successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var company = await _companyService.GetByIdAsync(id);

            if (company == null)
                return NotFound();

            var model = new CompanyViewModel
            {
                CompanyId = company.CompanyId,
                CompanyName = company.CompanyName,
                BusinessType = company.BusinessType,
                RegistrationNumber = company.RegistrationNumber,
                PhoneNumber = company.PhoneNumber,
                Email = company.Email,
                Address = company.Address,
                IsActive = company.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CompanyViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var company = await _companyService.GetByIdAsync(model.CompanyId);

            if (company == null)
                return NotFound();

            company.CompanyName = model.CompanyName;
            company.BusinessType = model.BusinessType;
            company.RegistrationNumber = model.RegistrationNumber;
            company.PhoneNumber = model.PhoneNumber;
            company.Email = model.Email;
            company.Address = model.Address;
            company.IsActive = model.IsActive;

            await _companyService.UpdateAsync(company);

            TempData["Success"] = "Business updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _companyService.DeactivateAsync(id);

            TempData[result ? "Success" : "Error"] =
                result ? "Business deactivated." : "Business not found.";

            return RedirectToAction(nameof(Index));
        }
    }
}
