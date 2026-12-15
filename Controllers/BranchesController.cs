
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin,CompanyAdmin")]
    public class BranchesController : Controller
    {
        private readonly IBranchService _branchService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BranchesController(
            IBranchService branchService,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _branchService = branchService;
            _context = context;
            _userManager = userManager;
        }

        private async Task<int?> GetCurrentCompanyIdAsync()
        {
            var currentUser = await _userManager.GetUserAsync(User);

            return currentUser?.CompanyId;
        }

        private async Task<bool> CanAccessBranchAsync(Branch branch)
        {
            // System administrator can manage branches across companies.
            if (User.IsInRole("Admin"))
                return true;

            // Company administrator can only manage their own company's branches.
            if (User.IsInRole("CompanyAdmin"))
            {
                var companyId = await GetCurrentCompanyIdAsync();

                return companyId.HasValue &&
                       companyId.Value == branch.CompanyId;
            }

            return false;
        }

        private async Task LoadCompaniesAsync(
            int? selectedCompanyId = null)
        {
            var query = _context.Companies
                .Where(c => c.IsActive);

            if (User.IsInRole("CompanyAdmin"))
            {
                var companyId = await GetCurrentCompanyIdAsync();

                if (!companyId.HasValue)
                {
                    ViewBag.Companies = new SelectList(
                        Enumerable.Empty<Company>(),
                        "CompanyId",
                        "CompanyName");

                    return;
                }

                query = query.Where(c =>
                    c.CompanyId == companyId.Value);

                selectedCompanyId = companyId.Value;
            }

            var companies = await query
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
            List<Branch> branches;

            if (User.IsInRole("Admin"))
            {
                branches = await _branchService.GetAllAsync();
            }
            else
            {
                var companyId = await GetCurrentCompanyIdAsync();

                if (!companyId.HasValue)
                    return Forbid();

                branches = await _branchService
                    .GetByCompanyAsync(companyId.Value);
            }

            return View(branches);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (User.IsInRole("CompanyAdmin"))
            {
                var companyId = await GetCurrentCompanyIdAsync();

                if (!companyId.HasValue)
                    return Forbid();

                var companyIsActive = await _context.Companies
                    .AnyAsync(c =>
                        c.CompanyId == companyId.Value &&
                        c.IsActive);

                if (!companyIsActive)
                    return Forbid();
            }

            await LoadCompaniesAsync();

            var model = new BranchViewModel();

            if (User.IsInRole("CompanyAdmin"))
            {
                model.CompanyId =
                    (await GetCurrentCompanyIdAsync())!.Value;
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            BranchViewModel model)
        {
            // Never trust a CompanyId submitted by a CompanyAdmin.
            if (User.IsInRole("CompanyAdmin"))
            {
                var companyId = await GetCurrentCompanyIdAsync();

                if (!companyId.HasValue)
                    return Forbid();

                model.CompanyId = companyId.Value;

                // Remove validation based on the originally submitted value.
                ModelState.Remove(nameof(model.CompanyId));
            }

            if (!ModelState.IsValid)
            {
                await LoadCompaniesAsync(model.CompanyId);
                return View(model);
            }

            var branch = new Branch
            {
                CompanyId = model.CompanyId,
                BranchName = model.BranchName.Trim(),
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                IsMainBranch = model.IsMainBranch,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _branchService.CreateWithManagerAsync(
                branch,
                model.ManagerFullName,
                model.ManagerEmail,
                model.ManagerPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                await LoadCompaniesAsync(model.CompanyId);
                return View(model);
            }

            TempData["Success"] =
                "Branch and its Branch Manager account created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var branch = await _branchService.GetByIdAsync(id);

            if (branch == null)
                return NotFound();

            if (!await CanAccessBranchAsync(branch))
                return Forbid();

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
        public async Task<IActionResult> Edit(
            BranchViewModel model)
        {
            var existingBranch =
                await _branchService.GetByIdAsync(model.BranchId);

            if (existingBranch == null)
                return NotFound();

            if (!await CanAccessBranchAsync(existingBranch))
                return Forbid();

            // Company ownership cannot be changed through this form.
            model.CompanyId = existingBranch.CompanyId;

            ModelState.Remove(nameof(model.CompanyId));

            // Manager account fields are only required during branch creation.
            ModelState.Remove(nameof(model.ManagerFullName));
            ModelState.Remove(nameof(model.ManagerEmail));
            ModelState.Remove(nameof(model.ManagerPassword));
            ModelState.Remove(nameof(model.ConfirmManagerPassword));

            if (!ModelState.IsValid)
            {
                await LoadCompaniesAsync(existingBranch.CompanyId);
                return View(model);
            }

            var branch = new Branch
            {
                BranchId = model.BranchId,
                CompanyId = existingBranch.CompanyId,
                BranchName = model.BranchName.Trim(),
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

            TempData["Success"] =
                "Branch updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var branch = await _branchService.GetByIdAsync(id);

            if (branch == null)
                return NotFound();

            if (!await CanAccessBranchAsync(branch))
                return Forbid();

            var result = await _branchService.DeactivateAsync(id);

            TempData[result ? "Success" : "Error"] =
                result
                    ? "Branch deactivated successfully."
                    : "Could not deactivate branch.";

            return RedirectToAction(nameof(Index));
        }
    }
}
