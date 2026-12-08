
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(
            IUserService userService,
            UserManager<ApplicationUser> userManager)
        {
            _userService = userService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var staff = await _userService.GetStaffAsync();

            return View(staff);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();

            return View(new UserViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(
                    nameof(model.Password),
                    "Password is required.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            var result = await _userService.CreateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to create staff account. Check the information provided.");

                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            TempData["Success"] = "Staff account created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
                return NotFound();

            if (await _userManager.IsInRoleAsync(user, "Admin"))
                return Forbid();

            var model = new UserViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                CompanyId = user.CompanyId ?? 0,
                BranchId = user.BranchId ?? 0,
                Role = "Staff",
                IsActive = user.IsActive
            };

            await LoadDropdownsAsync(model.CompanyId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserViewModel model)
        {
            ModelState.Remove(nameof(model.Password));

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            var result = await _userService.UpdateAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to update staff account.");

                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            TempData["Success"] = "Staff account updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(string id)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser != null && currentUser.Id == id)
            {
                TempData["Error"] =
                    "You cannot deactivate your own account.";

                return RedirectToAction(nameof(Index));
            }

            var result = await _userService.DeactivateAsync(id);

            if (result)
            {
                TempData["Success"] =
                    "Staff account deactivated successfully.";
            }
            else
            {
                TempData["Error"] =
                    "Unable to deactivate this account.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetBranches(int companyId)
        {
            var branches = await _userService
                .GetBranchesByCompanyAsync(companyId);

            var result = branches.Select(b => new
            {
                value = b.BranchId,
                text = b.BranchName
            });

            return Json(result);
        }

        private async Task LoadDropdownsAsync(int? selectedCompanyId = null)
        {
            var companies = await _userService.GetActiveCompaniesAsync();

            ViewBag.Companies = new SelectList(
                companies,
                "CompanyId",
                "CompanyName",
                selectedCompanyId);

            var branches = selectedCompanyId.HasValue
                ? await _userService.GetBranchesByCompanyAsync(
                    selectedCompanyId.Value)
                : new List<Branch>();

            ViewBag.Branches = new SelectList(
                branches,
                "BranchId",
                "BranchName");
        }
    }
}
