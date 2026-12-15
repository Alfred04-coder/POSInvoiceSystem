
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CompaniesController : Controller
    {
        private readonly ICompanyService _companyService;

        public CompaniesController(ICompanyService companyService)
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
                CompanyName = model.CompanyName.Trim(),
                BusinessType = model.BusinessType.Trim(),
                RegistrationNumber = model.RegistrationNumber,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                Address = model.Address,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _companyService.CreateWithAdminAsync(
                company,
                model.CompanyAdminFullName,
                model.CompanyAdminEmail,
                model.CompanyAdminPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                return View(model);
            }

            TempData["SuccessMessage"] =
                "Company and Company Administrator account created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _companyService.DeactivateAsync(id);

            if (!result)
            {
                TempData["ErrorMessage"] =
                    "The company could not be deactivated.";
            }
            else
            {
                TempData["SuccessMessage"] =
                    "Company deactivated successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
