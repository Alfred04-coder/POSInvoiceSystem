
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        private const long MaxImageSize = 5 * 1024 * 1024;

        public ProductService(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .AsNoTracking()
                .Include(p => p.Company)
                .Include(p => p.Category)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }

        public async Task<List<Product>> GetByCompanyAsync(int companyId)
        {
            return await _context.Products
                .AsNoTracking()
                .Include(p => p.Company)
                .Include(p => p.Category)
                .Where(p => p.CompanyId == companyId)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Company)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<List<Company>> GetActiveCompaniesAsync()
        {
            return await _context.Companies
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        public async Task<List<Category>> GetCategoriesByCompanyAsync(int companyId)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && c.IsActive)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<bool> CreateAsync(ProductViewModel model)
        {
            var companyExists = await _context.Companies
                .AnyAsync(c =>
                    c.CompanyId == model.CompanyId &&
                    c.IsActive);

            if (!companyExists)
                return false;

            var categoryExists = await _context.Categories
                .AnyAsync(c =>
                    c.CategoryId == model.CategoryId &&
                    c.CompanyId == model.CompanyId &&
                    c.IsActive);

            if (!categoryExists)
                return false;

            if (model.CostPrice <= 0 || model.SellingPrice <= 0)
                return false;

            var sku = Normalize(model.SKU);
            var barcode = Normalize(model.Barcode);

            if (await IsDuplicateAsync(
                model.CompanyId, sku, barcode, null))
                return false;

            string? imagePath = null;

            if (model.ImageFile != null)
            {
                if (!IsValidImage(model.ImageFile))
                    return false;

                imagePath = await SaveImageAsync(model.ImageFile);
            }

            var product = new Product
            {
                CompanyId = model.CompanyId,
                CategoryId = model.CategoryId,
                ProductName = model.ProductName.Trim(),
                SKU = sku,
                Barcode = barcode,
                CostPrice = model.CostPrice,
                SellingPrice = model.SellingPrice,
                ImagePath = imagePath,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                _context.Products.Add(product);

                var saved = await _context.SaveChangesAsync() > 0;

                if (!saved)
                {
                    if (imagePath != null)
                        DeleteImage(imagePath);

                    return false;
                }

                // Generate an internal barcode if none was supplied.
                if (string.IsNullOrWhiteSpace(product.Barcode))
                {
                    product.Barcode = GenerateInternalBarcode(product.ProductId);

                    await _context.SaveChangesAsync();
                }

                return true;
            }
            catch
            {
                if (imagePath != null)
                    DeleteImage(imagePath);

                throw;
            }
        }

        public async Task<bool> UpdateAsync(ProductViewModel model)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p =>
                    p.ProductId == model.ProductId);

            if (product == null)
                return false;

            var companyExists = await _context.Companies
                .AnyAsync(c =>
                    c.CompanyId == model.CompanyId &&
                    c.IsActive);

            if (!companyExists)
                return false;

            var categoryExists = await _context.Categories
                .AnyAsync(c =>
                    c.CategoryId == model.CategoryId &&
                    c.CompanyId == model.CompanyId &&
                    c.IsActive);

            if (!categoryExists)
                return false;

            if (model.CostPrice <= 0 || model.SellingPrice <= 0)
                return false;

            var sku = Normalize(model.SKU);
            var barcode = Normalize(model.Barcode);

            if (await IsDuplicateAsync(
                model.CompanyId, sku, barcode, model.ProductId))
                return false;

            string? newImagePath = null;
            var oldImagePath = product.ImagePath;

            if (model.ImageFile != null)
            {
                if (!IsValidImage(model.ImageFile))
                    return false;

                newImagePath = await SaveImageAsync(model.ImageFile);
            }

            product.CompanyId = model.CompanyId;
            product.CategoryId = model.CategoryId;
            product.ProductName = model.ProductName.Trim();
            product.SKU = sku;
            product.Barcode = barcode;
            product.CostPrice = model.CostPrice;
            product.SellingPrice = model.SellingPrice;
            product.IsActive = model.IsActive;

            if (newImagePath != null)
                product.ImagePath = newImagePath;

            try
            {
                var saved = await _context.SaveChangesAsync() > 0;

                if (saved && newImagePath != null && oldImagePath != null)
                    DeleteImage(oldImagePath);

                if (!saved && newImagePath != null)
                    DeleteImage(newImagePath);

                return saved;
            }
            catch
            {
                if (newImagePath != null)
                    DeleteImage(newImagePath);

                throw;
            }
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return false;

            product.IsActive = false;

            return await _context.SaveChangesAsync() > 0;
        }


        public async Task<BranchProductAssignmentViewModel?>
            GetBranchAssignmentAsync(int productId)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (product == null)
                return null;

            var branches = await _context.Branches
                .AsNoTracking()
                .Where(b =>
                    b.CompanyId == product.CompanyId &&
                    b.IsActive)
                .OrderBy(b => b.BranchName)
                .ToListAsync();

            var selectedBranchIds = await _context.BranchProducts
                .AsNoTracking()
                .Where(bp =>
                    bp.CompanyId == product.CompanyId &&
                    bp.ProductId == productId &&
                    bp.IsActive)
                .Select(bp => bp.BranchId)
                .ToListAsync();

            return new BranchProductAssignmentViewModel
            {
                ProductId = product.ProductId,
                CompanyId = product.CompanyId,
                ProductName = product.ProductName,
                Branches = branches,
                SelectedBranchIds = selectedBranchIds
            };
        }

        public async Task<bool> UpdateBranchAssignmentsAsync(
            int productId,
            List<int> branchIds)
        {
            branchIds = branchIds
                .Distinct()
                .ToList();

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (product == null || !product.IsActive)
                return false;

            // All selected branches must be active and belong
            // to the same company as the product.
            var validBranchIds = await _context.Branches
                .Where(b =>
                    b.CompanyId == product.CompanyId &&
                    b.IsActive &&
                    branchIds.Contains(b.BranchId))
                .Select(b => b.BranchId)
                .ToListAsync();

            if (validBranchIds.Count != branchIds.Count)
                return false;

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var existingAssignments = await _context.BranchProducts
                    .Where(bp =>
                        bp.CompanyId == product.CompanyId &&
                        bp.ProductId == productId)
                    .ToListAsync();

                // Deactivate assignments that are no longer selected.
                foreach (var assignment in existingAssignments)
                {
                    assignment.IsActive =
                        validBranchIds.Contains(assignment.BranchId);
                }

                // Add new assignments or reactivate old ones.
                foreach (var branchId in validBranchIds)
                {
                    var existing = existingAssignments
                        .FirstOrDefault(bp => bp.BranchId == branchId);

                    if (existing == null)
                    {
                        _context.BranchProducts.Add(new BranchProduct
                        {
                            CompanyId = product.CompanyId,
                            BranchId = branchId,
                            ProductId = productId,
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                    else
                    {
                        existing.IsActive = true;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private bool IsValidImage(
            Microsoft.AspNetCore.Http.IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            var allowedTypes = new Dictionary<string, string>
            {
                { ".jpg", "image/jpeg" },
                { ".jpeg", "image/jpeg" },
                { ".png", "image/png" },
                { ".webp", "image/webp" }
            };

            return file.Length > 0 &&
                   file.Length <= MaxImageSize &&
                   allowedTypes.TryGetValue(extension, out var contentType) &&
                   file.ContentType.Equals(
                       contentType,
                       StringComparison.OrdinalIgnoreCase);
        }

        private async Task<string> SaveImageAsync(
            Microsoft.AspNetCore.Http.IFormFile file)
        {
            var webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            var uploadFolder = Path.Combine(
                webRoot, "uploads", "products");

            Directory.CreateDirectory(uploadFolder);

            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            var fileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/products/{fileName}";
        }

        private void DeleteImage(string imagePath)
        {
            var webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            var relativePath = imagePath.TrimStart('/')
                .Replace('/', Path.DirectorySeparatorChar);

            var fullPath = Path.GetFullPath(
                Path.Combine(webRoot, relativePath));

            var rootPath = Path.GetFullPath(webRoot)
                .TrimEnd(Path.DirectorySeparatorChar)
                + Path.DirectorySeparatorChar;

            if (fullPath.StartsWith(
                rootPath, StringComparison.OrdinalIgnoreCase) &&
                File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        private async Task<bool> IsDuplicateAsync(
            int companyId,
            string? sku,
            string? barcode,
            int? excludeProductId)
        {
            var query = _context.Products
                .Where(p => p.CompanyId == companyId);

            if (excludeProductId.HasValue)
            {
                query = query.Where(p =>
                    p.ProductId != excludeProductId.Value);
            }

            if (sku != null)
            {
                var duplicateSku = await query.AnyAsync(p =>
                    p.SKU != null &&
                    p.SKU.ToLower() == sku.ToLower());

                if (duplicateSku)
                    return true;
            }

            if (barcode != null)
            {
                var duplicateBarcode = await query.AnyAsync(p =>
                    p.Barcode != null &&
                    p.Barcode.ToLower() == barcode.ToLower());

                if (duplicateBarcode)
                    return true;
            }

            return false;
        }

        private static string? Normalize(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        private static string GenerateInternalBarcode(int productId)
        {
            // Prefix 20 is reserved for restricted-distribution numbering.
            var barcodeBody = "20" + productId.ToString("D10");

            int sum = 0;

            for (int i = 0; i < barcodeBody.Length; i++)
            {
                int digit = int.Parse(barcodeBody[i].ToString());

                sum += i % 2 == 0 ? digit : digit * 3;
            }

            int checkDigit = (10 - (sum % 10)) % 10;

            return barcodeBody + checkDigit;
        }
    }
}
