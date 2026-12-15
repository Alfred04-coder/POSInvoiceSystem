
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var currentUser = await _userManager.GetUserAsync(User);

                if (currentUser != null)
                {
                    var dashboard = await GetDashboardRedirectAsync(currentUser);

                    if (dashboard != null)
                        return dashboard;
                }

                await _signInManager.SignOutAsync();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No account exists with this email address.");

                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "This account is inactive. Please contact your administrator.");

                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var dashboard = await GetDashboardRedirectAsync(user);

                if (dashboard != null)
                    return dashboard;

                await _signInManager.SignOutAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "This account has no valid application role or branch/company assignment.");

                return View(model);
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "This account is locked. Please try again later.");
            }
            else if (result.IsNotAllowed)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Sign-in is not currently allowed for this account.");
            }
            else if (result.RequiresTwoFactor)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Two-factor authentication is required.");
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "The password is incorrect.");
            }

            return View(model);
        }

        private async Task<IActionResult?> GetDashboardRedirectAsync(
            ApplicationUser user)
        {
            // System administrator
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }

            // Company administrator
            if (await _userManager.IsInRoleAsync(user, "CompanyAdmin"))
            {
                if (user.CompanyId == null || user.BranchId != null)
                    return null;

                return RedirectToAction("Index", "CompanyDashboard");
            }

            // Branch manager
            if (await _userManager.IsInRoleAsync(user, "BranchManager"))
            {
                if (user.CompanyId == null || user.BranchId == null)
                    return null;

                return RedirectToAction("Index", "BranchDashboard");
            }

            // Employee
            if (await _userManager.IsInRoleAsync(user, "Employee"))
            {
                if (user.CompanyId == null || user.BranchId == null)
                    return null;

                return RedirectToAction("Index", "Employee");
            }

            // Legacy Staff accounts
            if (await _userManager.IsInRoleAsync(user, "Staff"))
            {
                return RedirectToAction("Index", "Staff");
            }

            return null;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
