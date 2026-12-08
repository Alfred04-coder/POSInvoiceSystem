
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;
using POSInvoiceSystem.ViewModels;

namespace POSInvoiceSystem.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Retrieve all customers
        public async Task<List<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .AsNoTracking()
                .Include(c => c.Company)
                .OrderBy(c => c.CustomerName)
                .ToListAsync();
        }

        // Retrieve customers belonging to a specific business
        public async Task<List<Customer>> GetByCompanyAsync(int companyId)
        {
            return await _context.Customers
                .AsNoTracking()
                .Include(c => c.Company)
                .Where(c => c.CompanyId == companyId)
                .OrderBy(c => c.CustomerName)
                .ToListAsync();
        }

        // Retrieve one customer
        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers
                .Include(c => c.Company)
                .FirstOrDefaultAsync(c => c.CustomerId == id);
        }

        // Retrieve active businesses
        public async Task<List<Company>> GetActiveCompaniesAsync()
        {
            return await _context.Companies
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        // Create customer
        public async Task<bool> CreateAsync(CustomerViewModel model)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c =>
                    c.CompanyId == model.CompanyId &&
                    c.IsActive);

            if (company == null)
                return false;

            var customer = new Customer
            {
                CompanyId = model.CompanyId,
                CustomerName = model.CustomerName.Trim(),
                PhoneNumber = model.PhoneNumber?.Trim(),
                Email = model.Email?.Trim(),
                Address = model.Address?.Trim(),
                CreditLimit = model.CreditLimit,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Customers.AddAsync(customer);

            return await _context.SaveChangesAsync() > 0;
        }

        // Update customer
        public async Task<bool> UpdateAsync(CustomerViewModel model)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c =>
                    c.CustomerId == model.CustomerId);

            if (customer == null)
                return false;

            var company = await _context.Companies
                .FirstOrDefaultAsync(c =>
                    c.CompanyId == model.CompanyId &&
                    c.IsActive);

            if (company == null)
                return false;

            customer.CompanyId = model.CompanyId;
            customer.CustomerName = model.CustomerName.Trim();
            customer.PhoneNumber = model.PhoneNumber?.Trim();
            customer.Email = model.Email?.Trim();
            customer.Address = model.Address?.Trim();
            customer.CreditLimit = model.CreditLimit;
            customer.IsActive = model.IsActive;

            return await _context.SaveChangesAsync() > 0;
        }

        // Deactivate customer
        public async Task<bool> DeactivateAsync(int id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
                return false;

            customer.IsActive = false;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
