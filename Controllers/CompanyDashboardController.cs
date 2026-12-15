
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "CompanyAdmin")]
    public class CompanyDashboardController : Controller
    {
        private readonly ICompanyDashboardService _dashboardService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CompanyDashboardController(
            ICompanyDashboardService dashboardService,
            UserManager<ApplicationUser> userManager)
        {
            _dashboardService = dashboardService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? branchId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null ||
                !user.IsActive ||
                user.CompanyId == null ||
                user.BranchId != null)
            {
                await HttpContext.SignOutAsync(
                    IdentityConstants.ApplicationScheme);

                return RedirectToAction("Login", "Account");
            }

            var dashboard = await _dashboardService.GetDashboardAsync(
                user.CompanyId.Value,
                branchId);

            if (dashboard == null)
                return NotFound();

            return View(dashboard);
        }
    }
}
