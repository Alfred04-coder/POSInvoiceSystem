
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "BranchManager,Employee")]
    public class SalesController : Controller
    {
        private readonly ISaleService _saleService;
        private readonly UserManager<ApplicationUser> _userManager;

        public SalesController(
            ISaleService saleService,
            UserManager<ApplicationUser> userManager)
        {
            _saleService = saleService;
            _userManager = userManager;
        }

        private async Task<ApplicationUser?> GetCurrentUserAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null ||
                !user.IsActive ||
                !user.CompanyId.HasValue ||
                !user.BranchId.HasValue)
            {
                return null;
            }

            return user;
        }

        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();

            if (user == null)
                return Forbid();

            var sales = await _saleService.GetAllAsync();

            return View(sales);
        }

        public async Task<IActionResult> Details(int id)
        {
            var user = await GetCurrentUserAsync();

            if (user == null)
                return Forbid();

            // SaleService checks company and branch ownership.
            var sale = await _saleService.GetByIdAsync(id);

            if (sale == null)
                return NotFound();

            return View(sale);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var user = await GetCurrentUserAsync();

            if (user == null)
                return Forbid();

            var model = new SaleViewModel
            {
                CompanyId = user.CompanyId.Value,
                BranchId = user.BranchId.Value
            };

            model.Items.Add(new SaleItemViewModel());

            await LoadDropdownsAsync(
                user.CompanyId.Value,
                user.BranchId.Value);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleViewModel model)
        {
            var user = await GetCurrentUserAsync();

            if (user == null)
                return Forbid();

            // Never trust company or branch IDs submitted by the browser.
            model.CompanyId = user.CompanyId.Value;
            model.BranchId = user.BranchId.Value;

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(
                    user.CompanyId.Value,
                    user.BranchId.Value);

                return View(model);
            }

            var result = await _saleService.CompleteSaleAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Sale could not be completed. Check the assigned products and available stock.");

                await LoadDropdownsAsync(
                    user.CompanyId.Value,
                    user.BranchId.Value);

                return View(model);
            }

            TempData["Success"] =
                "Sale completed successfully. Stock was updated and an invoice was generated.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetBranches(int companyId)
        {
            var user = await GetCurrentUserAsync();

            if (user == null)
                return Forbid();

            if (companyId != user.CompanyId.Value)
                return Forbid();

            var branches =
                await _saleService.GetBranchesByCompanyAsync(companyId);

            return Json(branches.Select(b => new
            {
                branchId = b.BranchId,
                branchName = b.BranchName
            }));
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomers(int companyId)
        {
            var user = await GetCurrentUserAsync();

            if (user == null)
                return Forbid();

            if (companyId != user.CompanyId.Value)
                return Forbid();

            var customers =
                await _saleService.GetCustomersByCompanyAsync(companyId);

            return Json(customers.Select(c => new
            {
                customerId = c.CustomerId,
                customerName = c.CustomerName
            }));
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(
            int companyId,
            int branchId)
        {
            var user = await GetCurrentUserAsync();

            if (user == null)
                return Forbid();

            if (companyId != user.CompanyId.Value ||
                branchId != user.BranchId.Value)
            {
                return Forbid();
            }

            var products =
                await _saleService.GetProductsByBranchAsync(
                    companyId,
                    branchId);

            return Json(products.Select(p => new
            {
                productId = p.ProductId,
                productName = p.ProductName,
                sellingPrice = p.SellingPrice
            }));
        }

        private async Task LoadDropdownsAsync(
            int companyId,
            int branchId)
        {
            var companies =
                await _saleService.GetActiveCompaniesAsync();

            var branches =
                await _saleService.GetBranchesByCompanyAsync(companyId);

            var customers =
                await _saleService.GetCustomersByCompanyAsync(companyId);

            ViewBag.Companies = new SelectList(
                companies,
                "CompanyId",
                "CompanyName",
                companyId);

            ViewBag.Branches = new SelectList(
                branches,
                "BranchId",
                "BranchName",
                branchId);

            ViewBag.Customers = new SelectList(
                customers,
                "CustomerId",
                "CustomerName");
        }
    }
}
