using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "BranchManager")]
    public class BranchDashboardController : Controller
    {
        private readonly IBranchDashboardService _dashboardService;
        private readonly UserManager<ApplicationUser> _userManager;

        public BranchDashboardController(
            IBranchDashboardService dashboardService,
            UserManager<ApplicationUser> userManager)
        {
            _dashboardService = dashboardService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null ||
                !user.IsActive ||
                user.CompanyId == null ||
                user.BranchId == null)
            {
                await HttpContext.SignOutAsync(
                    IdentityConstants.ApplicationScheme);

                return RedirectToAction("Login", "Account");
            }

            var dashboard = await _dashboardService.GetDashboardAsync(
                user.CompanyId.Value,
                user.BranchId.Value);

            if (dashboard == null)
                return NotFound("The assigned branch could not be found or is inactive.");

            return View(dashboard);
        }
    }
}