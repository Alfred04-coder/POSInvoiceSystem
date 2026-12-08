
using Microsoft.EntityFrameworkCore;
using POSInvoiceSystem.Data;
using POSInvoiceSystem.Interfaces;
using POSInvoiceSystem.Models;

namespace POSInvoiceSystem.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ApplicationDbContext _context;

        public CompanyService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Company>> GetAllAsync()
        {
            return await _context.Companies
                .AsNoTracking()
                .OrderBy(c => c.CompanyName)
                .ToListAsync();
        }

        public async Task<Company?> GetByIdAsync(int id)
        {
            return await _context.Companies
                .FirstOrDefaultAsync(c => c.CompanyId == id);
        }

        public async Task<bool> CreateAsync(Company company)
        {
            _context.Companies.Add(company);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(Company company)
        {
            _context.Companies.Update(company);

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var company = await GetByIdAsync(id);

            if (company == null)
                return false;

            company.IsActive = false;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
