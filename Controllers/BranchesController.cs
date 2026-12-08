
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BranchesController : Controller
    {
        private readonly IBranchService _branchService;
        private readonly ApplicationDbContext _context;

        public BranchesController(
            IBranchService branchService,
            ApplicationDbContext context)
        {
            _branchService = branchService;
            _context = context;
        }

        private async Task LoadCompaniesAsync(int? selectedCompanyId = null)
        {
            var companies = await _context.Companies
                .Where(c => c.IsActive)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();

            ViewBag.Companies = new SelectList(
                companies,
                "CompanyId",
                "CompanyName",
                selectedCompanyId);
        }

        public async Task<IActionResult> Index()
        {
            var branches = await _branchService.GetAllAsync();

            return View(branches);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCompaniesAsync();

            return View(new BranchViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BranchViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCompaniesAsync(model.CompanyId);
                return View(model);
            }

            var branch = new Branch
            {
                CompanyId = model.CompanyId,
                BranchName = model.BranchName,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                IsMainBranch = model.IsMainBranch,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _branchService.CreateAsync(branch);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Could not create branch. Check that the business is active and does not already have a main branch.");

                await LoadCompaniesAsync(model.CompanyId);
                return View(model);
            }

            TempData["Success"] = "Branch created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var branch = await _branchService.GetByIdAsync(id);

            if (branch == null)
                return NotFound();

            var model = new BranchViewModel
            {
                BranchId = branch.BranchId,
                CompanyId = branch.CompanyId,
                BranchName = branch.BranchName,
                Address = branch.Address,
                PhoneNumber = branch.PhoneNumber,
                IsMainBranch = branch.IsMainBranch,
                IsActive = branch.IsActive
            };

            await LoadCompaniesAsync(model.CompanyId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BranchViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCompaniesAsync(model.CompanyId);
                return View(model);
            }

            var existingBranch = await _branchService.GetByIdAsync(model.BranchId);

            if (existingBranch == null)
                return NotFound();

            // A branch cannot be moved to another business.
            var branch = new Branch
            {
                BranchId = model.BranchId,
                CompanyId = existingBranch.CompanyId,
                BranchName = model.BranchName,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                IsMainBranch = model.IsMainBranch,
                IsActive = model.IsActive
            };

            var result = await _branchService.UpdateAsync(branch);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Could not update branch. Another main branch may already exist.");

                await LoadCompaniesAsync(existingBranch.CompanyId);
                return View(model);
            }

            TempData["Success"] = "Branch updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _branchService.DeactivateAsync(id);

            TempData[result ? "Success" : "Error"] =
                result ? "Branch deactivated successfully." : "Branch not found.";

            return RedirectToAction(nameof(Index));
        }
    }
}
