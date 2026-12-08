
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ApplicationDbContext _context;

        public SupplierService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Supplier>> GetAllAsync()
        {
            return await _context.Suppliers
                .AsNoTracking()
                .Include(s => s.Company)
                .OrderBy(s => s.SupplierName)
                .ToListAsync();
        }

        public async Task<List<Supplier>> GetByCompanyAsync(int companyId)
        {
            return await _context.Suppliers
                .AsNoTracking()
                .Include(s => s.Company)
                .Where(s => s.CompanyId == companyId)
                .OrderBy(s => s.SupplierName)
                .ToListAsync();
        }

        public async Task<Supplier?> GetByIdAsync(int id)
        {
            return await _context.Suppliers
                .Include(s => s.Company)
                .FirstOrDefaultAsync(s => s.SupplierId == id);
        }

        public async Task<List<Company>> GetActiveCompaniesAsync()
        {
            return await _context.Companies
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        public async Task<bool> CreateAsync(SupplierViewModel model)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c =>
                    c.CompanyId == model.CompanyId && c.IsActive);

            if (company == null)
                return false;

            var supplier = new Supplier
            {
                CompanyId = model.CompanyId,
                SupplierName = model.SupplierName.Trim(),
                PhoneNumber = model.PhoneNumber?.Trim(),
                Email = model.Email?.Trim(),
                Address = model.Address?.Trim(),
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Suppliers.Add(supplier);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(SupplierViewModel model)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == model.SupplierId);

            if (supplier == null)
                return false;

            var company = await _context.Companies
                .AnyAsync(c =>
                    c.CompanyId == model.CompanyId && c.IsActive);

            if (!company)
                return false;

            supplier.CompanyId = model.CompanyId;
            supplier.SupplierName = model.SupplierName.Trim();
            supplier.PhoneNumber = model.PhoneNumber?.Trim();
            supplier.Email = model.Email?.Trim();
            supplier.Address = model.Address?.Trim();
            supplier.IsActive = model.IsActive;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == id);

            if (supplier == null)
                return false;

            supplier.IsActive = false;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
