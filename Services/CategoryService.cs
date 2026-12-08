
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .Include(c => c.Company)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<List<Category>> GetByCompanyAsync(int companyId)
        {
            return await _context.Categories
                .AsNoTracking()
                .Include(c => c.Company)
                .Where(c => c.CompanyId == companyId)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Company)
                .FirstOrDefaultAsync(c => c.CategoryId == id);
        }

        public async Task<List<Company>> GetActiveCompaniesAsync()
        {
            return await _context.Companies
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        public async Task<bool> CreateAsync(CategoryViewModel model)
        {
            var companyExists = await _context.Companies
                .AnyAsync(c =>
                    c.CompanyId == model.CompanyId && c.IsActive);

            if (!companyExists)
                return false;

            var categoryName = model.CategoryName.Trim();

            var duplicate = await _context.Categories
                .AnyAsync(c =>
                    c.CompanyId == model.CompanyId &&
                    c.CategoryName.ToLower() == categoryName.ToLower());

            if (duplicate)
                return false;

            var category = new Category
            {
                CompanyId = model.CompanyId,
                CategoryName = categoryName,
                Description = model.Description?.Trim(),
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(CategoryViewModel model)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.CategoryId == model.CategoryId);

            if (category == null)
                return false;

            var companyExists = await _context.Companies
                .AnyAsync(c =>
                    c.CompanyId == model.CompanyId && c.IsActive);

            if (!companyExists)
                return false;

            var categoryName = model.CategoryName.Trim();

            var duplicate = await _context.Categories
                .AnyAsync(c =>
                    c.CompanyId == model.CompanyId &&
                    c.CategoryId != model.CategoryId &&
                    c.CategoryName.ToLower() == categoryName.ToLower());

            if (duplicate)
                return false;

            category.CompanyId = model.CompanyId;
            category.CategoryName = categoryName;
            category.Description = model.Description?.Trim();
            category.IsActive = model.IsActive;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                return false;

            var hasProducts = await _context.Products
                .AnyAsync(p =>
                    p.CompanyId == category.CompanyId &&
                    p.CategoryId == category.CategoryId);

            if (hasProducts)
                return false;

            category.IsActive = false;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}