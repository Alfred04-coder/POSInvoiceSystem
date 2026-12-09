
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SalesController : Controller
    {
        private readonly ISaleService _saleService;

        public SalesController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        public async Task<IActionResult> Index()
        {
            var sales = await _saleService.GetAllAsync();
            return View(sales);
        }

        public async Task<IActionResult> Details(int id)
        {
            var sale = await _saleService.GetByIdAsync(id);

            if (sale == null)
                return NotFound();

            return View(sale);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();

            var model = new SaleViewModel();

            model.Items.Add(new SaleItemViewModel());

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            var result = await _saleService.CompleteSaleAsync(model);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Sale could not be completed. Please check the selected products and available stock.");

                await LoadDropdownsAsync(model.CompanyId);
                return View(model);
            }

            TempData["Success"] =
                "Sale completed successfully. Stock was updated and an invoice was generated.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetBranches(int companyId)
        {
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
            var customers =
                await _saleService.GetCustomersByCompanyAsync(companyId);

            return Json(customers.Select(c => new
            {
                customerId = c.CustomerId,
                customerName = c.CustomerName
            }));
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(int companyId)
        {
            var products =
                await _saleService.GetProductsByCompanyAsync(companyId);

            return Json(products.Select(p => new
            {
                productId = p.ProductId,
                productName = p.ProductName,
                sellingPrice = p.SellingPrice
            }));
        }

        private async Task LoadDropdownsAsync(int? companyId = null)
        {
            var companies =
                await _saleService.GetActiveCompaniesAsync();

            var branches = companyId.HasValue
                ? await _saleService.GetBranchesByCompanyAsync(companyId.Value)
                : new List<POSInvoiceSystem.Models.Branch>();

            var customers = companyId.HasValue
                ? await _saleService.GetCustomersByCompanyAsync(companyId.Value)
                : new List<POSInvoiceSystem.Models.Customer>();

            ViewBag.Companies = new SelectList(
                companies,
                "CompanyId",
                "CompanyName",
                companyId);

            ViewBag.Branches = new SelectList(
                branches,
                "BranchId",
                "BranchName");

            ViewBag.Customers = new SelectList(
                customers,
                "CustomerId",
                "CustomerName");
        }
    }
}
